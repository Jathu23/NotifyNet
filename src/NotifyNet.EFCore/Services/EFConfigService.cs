using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFConfigService : INotifyNetConfigService
{
    private readonly NotifyNetDbContext _db;

    public EFConfigService(NotifyNetDbContext db) => _db = db;

    public async Task AddAsync(AddTenantConfigRequest request, CancellationToken ct = default)
    {
        _db.TenantConfigs.Add(new NotifyNetTenantConfig
        {
            TenantId   = request.TenantId,
            Channel    = request.Channel,
            Provider   = request.Provider,
            ConfigJson = JsonSerializer.Serialize(request.Config)
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, UpdateTenantConfigRequest request, CancellationToken ct = default)
    {
        var entity = await _db.TenantConfigs.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Config {id} not found.");

        entity.ConfigJson = JsonSerializer.Serialize(request.Config);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.TenantConfigs.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Config {id} not found.");
        entity.IsActive = false;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<TenantConfigDto?> GetAsync(string? tenantId, int channel, CancellationToken ct = default)
    {
        var entity = await _db.TenantConfigs
            .Where(x => x.IsActive && x.TenantId == tenantId && x.Channel == channel)
            .FirstOrDefaultAsync(ct);

        return entity is null ? null : new TenantConfigDto
        {
            Id        = entity.Id,
            TenantId  = entity.TenantId,
            Channel   = entity.Channel,
            Provider  = entity.Provider,
            IsActive  = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }
}
