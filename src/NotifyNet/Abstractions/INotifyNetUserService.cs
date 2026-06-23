using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>
/// Manages users and their contact points stored in NotifyNet_Users + NotifyNet_UserContacts.
///
/// Register users here so that NotificationModel.ReceiverId is resolved automatically.
/// UserId is globally unique — no tenant scoping on the user identity itself.
/// (Tenant context lives on the notification and subscriptions, not on user storage.)
/// </summary>
public interface INotifyNetUserService
{
    /// <summary>Adds a new user. Throws if UserId already exists.</summary>
    Task<UserDto> AddAsync(AddUserRequest request, CancellationToken ct = default);

    /// <summary>Returns a user with all active contacts. Null if not found.</summary>
    Task<UserDto?> GetAsync(string userId, CancellationToken ct = default);

    /// <summary>Updates DisplayName and/or IsActive.</summary>
    Task UpdateAsync(string userId, string? displayName, bool? isActive, CancellationToken ct = default);

    /// <summary>Permanently deletes the user and all their contacts.</summary>
    Task DeleteAsync(string userId, CancellationToken ct = default);

    /// <summary>Adds a contact (email / phone / FCM token) to an existing user.</summary>
    Task<ContactDto> AddContactAsync(string userId, AddContactRequest request, CancellationToken ct = default);

    /// <summary>Removes a single contact by its ID.</summary>
    Task RemoveContactAsync(Guid contactId, CancellationToken ct = default);

    /// <summary>Returns all active contacts for a user.</summary>
    Task<List<ContactDto>> GetContactsAsync(string userId, CancellationToken ct = default);
}
