using NotifyNet.Models.Internal;

namespace NotifyNet.Abstractions;

/// <summary>
/// Internal interface for executing a single notification delivery.
/// Implemented in NotifyNet.EFCore — handles template lookup,
/// receiver resolution, config resolution, binding, and sending.
/// </summary>
internal interface INotificationExecutor
{
    Task ExecuteAsync(NotificationJobContext context, int channel, CancellationToken ct = default);
}
