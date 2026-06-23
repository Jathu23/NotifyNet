using NotifyNet.Models;

namespace NotifyNet.Abstractions;

/// <summary>
/// Stores an in-app notification.
/// Implemented in NotifyNet.EFCore — no external provider needed.
/// </summary>
internal interface IInAppSender
{
    Task SendAsync(InAppMessage message, CancellationToken ct = default);
}
