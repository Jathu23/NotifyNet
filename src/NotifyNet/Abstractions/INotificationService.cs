using NotifyNet.Models;

namespace NotifyNet.Abstractions;

/// <summary>
/// Main entry point for sending notifications.
/// Inject this interface anywhere in your application.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Validates and queues one or more notifications for delivery.
    /// Returns immediately — delivery happens in the background.
    /// </summary>
    /// <exception cref="Exceptions.NotifyNetValidationException">
    /// Thrown synchronously if any notification fails validation.
    /// </exception>
    Task SendAsync(
        IReadOnlyList<NotificationModel> notifications,
        CancellationToken ct = default);
}
