using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.Abstractions;

/// <summary>Query notification logs from NotifyNet_Logs. Read-only.</summary>
public interface INotifyNetLogService
{
    Task<IReadOnlyList<LogDto>> GetAsync(LogQuery query, CancellationToken ct = default);
    Task<LogDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
