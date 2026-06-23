using global::Hangfire;
using NotifyNet.Abstractions;
using NotifyNet.Enums;
using NotifyNet.Models.Internal;

namespace NotifyNet.Hangfire;

/// <summary>
/// Implements INotificationScheduler using Hangfire.
/// Delay → BackgroundJob.Schedule with TimeSpan.
/// Scheduled → BackgroundJob.Schedule with DateTimeOffset.
/// Priority → maps to Hangfire queue name.
/// </summary>
internal sealed class HangfireScheduler : INotificationScheduler
{
    private readonly IBackgroundJobClient _client;

    public HangfireScheduler(IBackgroundJobClient client)
    {
        _client = client;
    }

    public Task ScheduleDelayAsync(NotificationJobContext context, TimeSpan delay)
    {
        var queue = GetQueue(context.Priority);

        _client.Schedule<NotificationJob>(
            queue,
            job => job.ExecuteAsync(context),
            delay);

        return Task.CompletedTask;
    }

    public Task ScheduleAtAsync(NotificationJobContext context, DateTimeOffset scheduledAt)
    {
        var queue = GetQueue(context.Priority);

        _client.Schedule<NotificationJob>(
            queue,
            job => job.ExecuteAsync(context),
            scheduledAt);

        return Task.CompletedTask;
    }

    public Task<bool> CancelAsync(string hangfireJobId)
    {
        var deleted = _client.Delete(hangfireJobId);
        return Task.FromResult(deleted);
    }

    private static string GetQueue(NotificationPriority priority) => priority switch
    {
        NotificationPriority.High => "critical",
        NotificationPriority.Low  => "low",
        _                         => "default"
    };
}
