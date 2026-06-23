using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFStrategyService : INotifyNetStrategyService
{
    private readonly NotifyNetDbContext _db;

    public EFStrategyService(NotifyNetDbContext db) => _db = db;

    public async Task AddAsync(AddStrategyRequest request, CancellationToken ct = default)
    {
        var exists = await _db.ChannelStrategies.AnyAsync(s =>
            s.TenantId         == request.TenantId         &&
            s.NotificationType == request.NotificationType &&
            s.Channel          == request.Channel, ct);

        if (exists)
            throw new InvalidOperationException(
                $"A strategy for NotificationType={request.NotificationType} Channel={request.Channel} " +
                $"TenantId={request.TenantId ?? "global"} already exists.");

        _db.ChannelStrategies.Add(new NotifyNetChannelStrategy
        {
            TenantId         = request.TenantId,
            NotificationType = request.NotificationType,
            Channel          = request.Channel,
            Priority         = request.Priority,
            IsEnabled        = request.IsEnabled
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task EnableAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.ChannelStrategies.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Strategy {id} not found.");
        entity.IsEnabled = true;
        await _db.SaveChangesAsync(ct);
    }

    public async Task DisableAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.ChannelStrategies.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Strategy {id} not found.");
        entity.IsEnabled = false;
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.ChannelStrategies.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Strategy {id} not found.");
        _db.ChannelStrategies.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<StrategyDto>> GetAllAsync(
        string? tenantId,
        int?    notificationType = null,
        CancellationToken ct    = default)
    {
        var query = _db.ChannelStrategies.Where(x => x.TenantId == tenantId);
        if (notificationType.HasValue)
            query = query.Where(x => x.NotificationType == notificationType.Value);

        var list = await query.OrderBy(x => x.Priority).ToListAsync(ct);
        return list.Select(e => new StrategyDto
        {
            Id               = e.Id,
            TenantId         = e.TenantId,
            NotificationType = e.NotificationType,
            Channel          = e.Channel,
            Priority         = e.Priority,
            IsEnabled        = e.IsEnabled
        }).ToList();
    }
}
