using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFLogService : INotifyNetLogService
{
    private readonly NotifyNetDbContext _db;

    public EFLogService(NotifyNetDbContext db) => _db = db;

    public async Task<IReadOnlyList<LogDto>> GetAsync(LogQuery query, CancellationToken ct = default)
    {
        var q = _db.Logs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.TenantId))   q = q.Where(x => x.TenantId         == query.TenantId);
        if (!string.IsNullOrWhiteSpace(query.ReceiverId)) q = q.Where(x => x.ReceiverId        == query.ReceiverId);
        if (query.NotificationType.HasValue)               q = q.Where(x => x.NotificationType == query.NotificationType);
        if (query.Channel.HasValue)                        q = q.Where(x => x.Channel          == query.Channel);
        if (query.Status.HasValue)                         q = q.Where(x => x.Status           == query.Status);
        if (query.From.HasValue)                           q = q.Where(x => x.CreatedAt        >= query.From.Value);
        if (query.To.HasValue)                             q = q.Where(x => x.CreatedAt        <= query.To.Value);

        var list = await q
            .OrderByDescending(x => x.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return list.Select(e => new LogDto
        {
            Id               = e.Id,
            JobId            = e.JobId,
            TenantId         = e.TenantId,
            ReceiverId       = e.ReceiverId,
            NotificationType = e.NotificationType,
            Channel          = e.Channel,
            Provider         = e.Provider,
            Status           = e.Status,
            RetryCount       = e.RetryCount,
            ErrorMessage     = e.ErrorMessage,
            SentAt           = e.SentAt,
            CreatedAt        = e.CreatedAt
        }).ToList();
    }

    public async Task<LogDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var e = await _db.Logs.FindAsync([id], ct);
        if (e is null) return null;

        return new LogDto
        {
            Id               = e.Id,
            JobId            = e.JobId,
            TenantId         = e.TenantId,
            ReceiverId       = e.ReceiverId,
            NotificationType = e.NotificationType,
            Channel          = e.Channel,
            Provider         = e.Provider,
            Status           = e.Status,
            RetryCount       = e.RetryCount,
            ErrorMessage     = e.ErrorMessage,
            SentAt           = e.SentAt,
            CreatedAt        = e.CreatedAt
        };
    }
}
