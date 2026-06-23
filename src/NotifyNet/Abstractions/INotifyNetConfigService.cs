using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>Manage tenant provider configs stored in NotifyNet_TenantConfigs.</summary>
public interface INotifyNetConfigService
{
    Task AddAsync(AddTenantConfigRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateTenantConfigRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<TenantConfigDto?> GetAsync(string? tenantId, int channel, CancellationToken ct = default);
}
