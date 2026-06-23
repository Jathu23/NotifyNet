using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>Manage channel strategies stored in NotifyNet_ChannelStrategies.</summary>
public interface INotifyNetStrategyService
{
    Task AddAsync(AddStrategyRequest request, CancellationToken ct = default);
    Task EnableAsync(Guid id, CancellationToken ct = default);
    Task DisableAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<StrategyDto>> GetAllAsync(string? tenantId, int? notificationType = null, CancellationToken ct = default);
}
