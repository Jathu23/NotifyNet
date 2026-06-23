using Fluid;
using Microsoft.EntityFrameworkCore;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Exceptions;
using NotifyNet.Models.Requests;
using NotifyNet.Models.Responses;

namespace NotifyNet.EFCore.Services;

internal sealed class EFTemplateService : INotifyNetTemplateService
{
    private readonly NotifyNetDbContext _db;
    private static readonly FluidParser _fluidParser = new();

    public EFTemplateService(NotifyNetDbContext db) => _db = db;

    public async Task AddAsync(AddTemplateRequest request, CancellationToken ct = default)
    {
        ValidateLiquidSyntax(request.Subject, nameof(request.Subject));
        ValidateLiquidSyntax(request.Body,    nameof(request.Body));

        _db.Templates.Add(new NotifyNetTemplate
        {
            TenantId         = request.TenantId,
            NotificationType = request.NotificationType,
            Channel          = request.Channel,
            Subject          = request.Subject,
            Body             = request.Body,
            Language         = request.Language
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, UpdateTemplateRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Templates.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Template {id} not found.");

        if (request.Subject is not null)
        {
            ValidateLiquidSyntax(request.Subject, nameof(request.Subject));
            entity.Subject = request.Subject;
        }

        if (request.Body is not null)
        {
            ValidateLiquidSyntax(request.Body, nameof(request.Body));
            entity.Body = request.Body;
        }

        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private static void ValidateLiquidSyntax(string? template, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(template)) return;

        if (!_fluidParser.TryParse(template, out _, out var error))
            throw new NotifyNetValidationException(
                [$"Template {fieldName} has invalid Liquid syntax: {error}"]);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Templates.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"Template {id} not found.");

        entity.IsActive  = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<TemplateDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Templates.FindAsync([id], ct);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<TemplateDto>> GetAllAsync(
        string? tenantId,
        int?    notificationType = null,
        int?    channel          = null,
        CancellationToken ct    = default)
    {
        var query = _db.Templates.Where(x => x.IsActive && x.TenantId == tenantId);

        if (notificationType.HasValue) query = query.Where(x => x.NotificationType == notificationType.Value);
        if (channel.HasValue)          query = query.Where(x => x.Channel          == channel.Value);

        var list = await query.ToListAsync(ct);
        return list.Select(MapToDto).ToList();
    }

    private static TemplateDto MapToDto(NotifyNetTemplate e) => new()
    {
        Id               = e.Id,
        TenantId         = e.TenantId,
        NotificationType = e.NotificationType,
        Channel          = e.Channel,
        Subject          = e.Subject,
        Body             = e.Body,
        Language         = e.Language,
        IsActive         = e.IsActive,
        CreatedAt        = e.CreatedAt,
        UpdatedAt        = e.UpdatedAt
    };
}
