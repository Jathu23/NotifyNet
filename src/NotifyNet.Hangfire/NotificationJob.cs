using NotifyNet.Abstractions;
using NotifyNet.Models.Internal;

namespace NotifyNet.Hangfire;

/// <summary>
/// Hangfire job that executes a scheduled/delayed notification.
/// Resolved from DI when the job fires — INotificationExecutor must be registered.
/// </summary>
internal class NotificationJob
{
    private readonly INotificationExecutor _executor;

    public NotificationJob(INotificationExecutor executor)
    {
        _executor = executor;
    }

    /// <summary>Called by Hangfire when the job is ready to execute.</summary>
    public async Task ExecuteAsync(NotificationJobContext context)
    {
        // channel = 0 → executor resolves channels from NotifyNet_ChannelStrategies
        await _executor.ExecuteAsync(context, channel: 0);
    }
}
