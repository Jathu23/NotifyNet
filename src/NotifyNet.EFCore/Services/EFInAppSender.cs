using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Models;

namespace NotifyNet.EFCore.Services;

internal sealed class EFInAppSender : IInAppSender
{
    private readonly NotifyNetDbContext _db;

    public EFInAppSender(NotifyNetDbContext db) => _db = db;

    public async Task SendAsync(InAppMessage message, CancellationToken ct = default)
    {
        _db.InAppNotifications.Add(new NotifyNetInAppNotification
        {
            ReceiverId       = message.ReceiverId,
            TenantId         = message.TenantId,
            NotificationType = message.NotificationType,
            Title            = message.Title,
            Body             = message.Body
        });

        await _db.SaveChangesAsync(ct);
    }
}
