using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFSubscriptionService : INotifyNetSubscriptionService
{
    private readonly NotifyNetDbContext _db;

    public EFSubscriptionService(NotifyNetDbContext db) => _db = db;

    public async Task OptOutAsync(
        string receiverId, string? tenantId,
        int? notificationType, int? channel,
        CancellationToken ct = default)
    {
        var existing = await FindAsync(receiverId, tenantId, notificationType, channel, ct);

        if (existing is not null)
        {
            existing.IsOptedOut = true;
            existing.UpdatedAt  = DateTime.UtcNow;
        }
        else
        {
            _db.Subscriptions.Add(new NotifyNetSubscription
            {
                ReceiverId       = receiverId,
                TenantId         = tenantId,
                NotificationType = notificationType,
                Channel          = channel,
                IsOptedOut       = true,
                UpdatedAt        = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task OptInAsync(
        string receiverId, string? tenantId,
        int? notificationType, int? channel,
        CancellationToken ct = default)
    {
        var existing = await FindAsync(receiverId, tenantId, notificationType, channel, ct);
        if (existing is null) return;

        existing.IsOptedOut = false;
        existing.UpdatedAt  = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<SubscriptionDto>> GetAsync(
        string receiverId, string? tenantId,
        CancellationToken ct = default)
    {
        var list = await _db.Subscriptions
            .Where(x => x.ReceiverId == receiverId && x.TenantId == tenantId)
            .ToListAsync(ct);

        return list.Select(e => new SubscriptionDto
        {
            ReceiverId       = e.ReceiverId,
            TenantId         = e.TenantId,
            NotificationType = e.NotificationType,
            Channel          = e.Channel,
            IsOptedOut       = e.IsOptedOut,
            UpdatedAt        = e.UpdatedAt
        }).ToList();
    }

    private Task<NotifyNetSubscription?> FindAsync(
        string receiverId, string? tenantId,
        int? notificationType, int? channel,
        CancellationToken ct)
        => _db.Subscriptions.FirstOrDefaultAsync(x =>
            x.ReceiverId       == receiverId       &&
            x.TenantId         == tenantId         &&
            x.NotificationType == notificationType &&
            x.Channel          == channel, ct);
}
