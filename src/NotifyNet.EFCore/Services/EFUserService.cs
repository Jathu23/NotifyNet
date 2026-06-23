using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFUserService : INotifyNetUserService
{
    private readonly NotifyNetDbContext _db;

    public EFUserService(NotifyNetDbContext db) => _db = db;

    // ──────────────────────────────────────────────────────────────────────────
    // Users
    // ──────────────────────────────────────────────────────────────────────────

    public async Task<UserDto> AddAsync(AddUserRequest request, CancellationToken ct = default)
    {
        var exists = await _db.Users.AnyAsync(u => u.UserId == request.UserId, ct);

        if (exists)
            throw new InvalidOperationException(
                $"NotifyNet: User '{request.UserId}' already exists.");

        var user = new NotifyNetUser
        {
            UserId      = request.UserId,
            DisplayName = request.DisplayName
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return MapUser(user);
    }

    public async Task<UserDto?> GetAsync(string userId, CancellationToken ct = default)
    {
        var user = await _db.Users
            .Include(u => u.Contacts.Where(c => c.IsActive))
            .FirstOrDefaultAsync(u => u.UserId == userId, ct);

        return user is null ? null : MapUser(user);
    }

    public async Task UpdateAsync(
        string userId, string? displayName, bool? isActive,
        CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId, ct)
            ?? throw new InvalidOperationException($"NotifyNet: User '{userId}' not found.");

        if (displayName is not null) user.DisplayName = displayName;
        if (isActive    is not null) user.IsActive    = isActive.Value;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(string userId, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId, ct);
        if (user is null) return;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync(ct);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Contacts
    // ──────────────────────────────────────────────────────────────────────────

    public async Task<ContactDto> AddContactAsync(
        string userId, AddContactRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId, ct)
            ?? throw new InvalidOperationException($"NotifyNet: User '{userId}' not found.");

        var contact = new NotifyNetUserContact
        {
            UserId      = user.Id,
            ContactType = request.ContactType,
            Value       = request.Value,
            IsPrimary   = request.IsPrimary,
            IsVerified  = request.IsVerified
        };

        _db.UserContacts.Add(contact);
        await _db.SaveChangesAsync(ct);
        return MapContact(contact);
    }

    public async Task RemoveContactAsync(Guid contactId, CancellationToken ct = default)
    {
        var contact = await _db.UserContacts.FindAsync([contactId], ct);
        if (contact is null) return;

        _db.UserContacts.Remove(contact);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<ContactDto>> GetContactsAsync(string userId, CancellationToken ct = default)
    {
        return await _db.UserContacts
            .Where(c => c.User.UserId == userId && c.IsActive)
            .Select(c => new ContactDto
            {
                Id          = c.Id,
                ContactType = c.ContactType,
                Value       = c.Value,
                IsPrimary   = c.IsPrimary,
                IsVerified  = c.IsVerified,
                IsActive    = c.IsActive
            })
            .ToListAsync(ct);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Mapping
    // ──────────────────────────────────────────────────────────────────────────

    private static UserDto MapUser(NotifyNetUser u) => new()
    {
        Id          = u.Id,
        UserId      = u.UserId,
        DisplayName = u.DisplayName,
        IsActive    = u.IsActive,
        CreatedAt   = u.CreatedAt,
        UpdatedAt   = u.UpdatedAt,
        Contacts    = u.Contacts.Select(MapContact).ToList()
    };

    private static ContactDto MapContact(NotifyNetUserContact c) => new()
    {
        Id          = c.Id,
        ContactType = c.ContactType,
        Value       = c.Value,
        IsPrimary   = c.IsPrimary,
        IsVerified  = c.IsVerified,
        IsActive    = c.IsActive
    };
}
