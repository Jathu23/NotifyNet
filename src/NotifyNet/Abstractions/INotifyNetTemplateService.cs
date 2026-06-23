using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>Manage notification templates stored in NotifyNet_Templates.</summary>
public interface INotifyNetTemplateService
{
    Task AddAsync(AddTemplateRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateTemplateRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<TemplateDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TemplateDto>> GetAllAsync(string? tenantId, int? notificationType = null, int? channel = null, CancellationToken ct = default);
}
