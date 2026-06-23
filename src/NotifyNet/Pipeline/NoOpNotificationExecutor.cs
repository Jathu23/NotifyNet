using NotifyNet.Abstractions;
using NotifyNet.Models.Internal;

namespace NotifyNet.Pipeline;

/// <summary>
/// Default no-op executor registered by AddNotifyNet().
/// Replaced by the real NotificationExecutor when UseEFCore() is called.
/// Useful when using IEmailSender directly without the full pipeline.
/// </summary>
internal sealed class NoOpNotificationExecutor : INotificationExecutor
{
    public Task ExecuteAsync(NotificationJobContext context, int channel, CancellationToken ct = default)
        => Task.CompletedTask;
}
