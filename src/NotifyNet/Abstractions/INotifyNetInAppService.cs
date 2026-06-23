using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>
/// Read, mark-as-read, and delete in-app notifications.
/// Inject this in your API controllers to expose in-app notification endpoints.
/// </summary>
public interface INotifyNetInAppService
{
    /// <summary>Get all notifications for a receiver. Unread first.</summary>
    Task<IReadOnlyList<InAppNotificationDto>> GetAsync(
        string receiverId, string? tenantId, CancellationToken ct = default);

    /// <summary>Get only unread notifications for a receiver.</summary>
    Task<IReadOnlyList<InAppNotificationDto>> GetUnreadAsync(
        string receiverId, string? tenantId, CancellationToken ct = default);

    /// <summary>Mark a single notification as read.</summary>
    Task MarkAsReadAsync(Guid id, CancellationToken ct = default);

    /// <summary>Mark all notifications for a receiver as read.</summary>
    Task MarkAllAsReadAsync(string receiverId, string? tenantId, CancellationToken ct = default);

    /// <summary>Delete a single notification.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>Get unread count for a receiver.</summary>
    Task<int> GetUnreadCountAsync(string receiverId, string? tenantId, CancellationToken ct = default);
}
