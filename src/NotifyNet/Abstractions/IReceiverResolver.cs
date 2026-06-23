using NotifyNet.Models;

namespace NotifyNet.Abstractions;

/// <summary>
/// Optional — resolves contact details from a custom user store.
///
/// You do NOT need to implement this. NotifyNet resolves ReceiverId contacts in this order:
///   1. DirectContact    — explicit list in NotificationModel (highest priority)
///   2. NotifyNet_Users  — built-in user table managed via INotifyNetUserService
///   3. IReceiverResolver — this interface (only if registered; advanced / bring-your-own-users)
///
/// Implement this only if you want to look up users from your own existing User table
/// instead of (or in addition to) the built-in NotifyNet_Users table.
/// </summary>
public interface IReceiverResolver
{
    /// <param name="receiverId">The user/receiver ID from NotificationModel.</param>
    /// <param name="tenantId">The tenant ID — use to scope the lookup if needed.</param>
    Task<NotificationReceiver> ResolveAsync(string receiverId, string? tenantId);
}
