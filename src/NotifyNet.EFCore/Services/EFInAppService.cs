using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFInAppService : INotifyNetInAppService
{
    private readonly NotifyNetDbContext _db;

    public EFInAppService(NotifyNetDbContext db) => _db = db;

    public async Task<IReadOnlyList<InAppNotificationDto>> GetAsync(
        string receiverId, string? tenantId, CancellationToken ct = default)
    {
        return await _db.InAppNotifications
            .Where(n => n.ReceiverId == receiverId && n.TenantId == tenantId)
            .OrderBy(n => n.IsRead)
            .ThenByDescending(n => n.CreatedAt)
            .Select(n => ToDto(n))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<InAppNotificationDto>> GetUnreadAsync(
        string receiverId, string? tenantId, CancellationToken ct = default)
    {
        return await _db.InAppNotifications
            .Where(n => n.ReceiverId == receiverId && n.TenantId == tenantId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => ToDto(n))
            .ToListAsync(ct);
    }

    public async Task MarkAsReadAsync(Guid id, CancellationToken ct = default)
    {
        var n = await _db.InAppNotifications.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"InApp notification {id} not found.");

        if (!n.IsRead)
        {
            n.IsRead = true;
            n.ReadAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task MarkAllAsReadAsync(string receiverId, string? tenantId, CancellationToken ct = default)
    {
        var unread = await _db.InAppNotifications
            .Where(n => n.ReceiverId == receiverId && n.TenantId == tenantId && !n.IsRead)
            .ToListAsync(ct);

        if (unread.Count == 0) return;

        var now = DateTime.UtcNow;
        foreach (var n in unread)
        {
            n.IsRead = true;
            n.ReadAt = now;
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var n = await _db.InAppNotifications.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"InApp notification {id} not found.");

        _db.InAppNotifications.Remove(n);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<int> GetUnreadCountAsync(
        string receiverId, string? tenantId, CancellationToken ct = default)
    {
        return await _db.InAppNotifications
            .CountAsync(n => n.ReceiverId == receiverId && n.TenantId == tenantId && !n.IsRead, ct);
    }

    private static InAppNotificationDto ToDto(NotifyNetInAppNotification n) => new()
    {
        Id               = n.Id,
        TenantId         = n.TenantId,
        ReceiverId       = n.ReceiverId,
        NotificationType = n.NotificationType,
        Title            = n.Title,
        Body             = n.Body,
        IsRead           = n.IsRead,
        CreatedAt        = n.CreatedAt,
        ReadAt           = n.ReadAt
    };
}
