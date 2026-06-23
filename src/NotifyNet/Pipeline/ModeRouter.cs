using Microsoft.Extensions.Logging;
using NotifyNet.Abstractions;
using NotifyNet.Enums;
using NotifyNet.Models.Internal;

namespace NotifyNet.Pipeline;

/// <summary>
/// Routes a NotificationJobContext based on its Mode:
///   Immediate  → executes directly, 3 in-process retries with backoff.
///               If all 3 fail → re-queues to INotificationScheduler (Hangfire) for a final retry in 5 minutes.
///   Delay      → delegates to INotificationScheduler.
///   Scheduled  → delegates to INotificationScheduler.
/// </summary>
internal sealed class ModeRouter
{
    private readonly INotificationExecutor   _executor;
    private readonly INotificationScheduler  _scheduler;
    private readonly ILogger<ModeRouter>     _logger;

    private const int MaxImmediateRetries  = 3;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMinutes(5);

    public ModeRouter(
        INotificationExecutor  executor,
        INotificationScheduler scheduler,
        ILogger<ModeRouter>    logger)
    {
        _executor  = executor;
        _scheduler = scheduler;
        _logger    = logger;
    }

    public async Task RouteAsync(NotificationJobContext context, CancellationToken ct)
    {
        switch (context.Mode)
        {
            case NotificationMode.Immediate:
                await ExecuteWithRetryAsync(context, ct);
                break;

            case NotificationMode.Delay:
                await _scheduler.ScheduleDelayAsync(context, context.Delay!.Value);
                break;

            case NotificationMode.Scheduled:
                await _scheduler.ScheduleAtAsync(context, context.ScheduledAt!.Value);
                break;
        }
    }

    private async Task ExecuteWithRetryAsync(NotificationJobContext context, CancellationToken ct)
    {
        for (int attempt = 1; attempt <= MaxImmediateRetries; attempt++)
        {
            try
            {
                await _executor.ExecuteAsync(context, channel: 0, ct);
                return; // success
            }
            catch (Exception ex) when (attempt < MaxImmediateRetries)
            {
                var wait = TimeSpan.FromSeconds(attempt * 2);

                _logger.LogWarning(ex,
                    "NotifyNet: Attempt {Attempt}/{Max} failed — Type={Type} TenantId={Tenant}. Retrying in {Sec}s.",
                    attempt, MaxImmediateRetries, context.NotificationType, context.TenantId, wait.TotalSeconds);

                await Task.Delay(wait, ct);
            }
            catch (Exception ex)
            {
                // All in-process retries exhausted — persist to Hangfire for a final retry
                _logger.LogError(ex,
                    "NotifyNet: All {Max} immediate attempts failed — Type={Type} TenantId={Tenant}. Scheduling persistent retry in {Min} min.",
                    MaxImmediateRetries, context.NotificationType, context.TenantId, RetryDelay.TotalMinutes);

                try
                {
                    // Re-queue as a Delay job — Hangfire persists this to DB so it survives restarts
                    await _scheduler.ScheduleDelayAsync(context, RetryDelay);

                    _logger.LogInformation(
                        "NotifyNet: Persistent retry scheduled — Type={Type} TenantId={Tenant} RetryAt={At}.",
                        context.NotificationType, context.TenantId, DateTimeOffset.UtcNow.Add(RetryDelay));
                }
                catch (Exception schedEx)
                {
                    // Hangfire not registered (NoOp scheduler) — log and give up
                    _logger.LogError(schedEx,
                        "NotifyNet: Could not schedule persistent retry (Hangfire not configured). Notification lost — Type={Type} TenantId={Tenant}.",
                        context.NotificationType, context.TenantId);
                }
            }
        }
    }
}
