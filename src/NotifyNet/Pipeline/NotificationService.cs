using System.Text.Json;
using System.Threading.Channels;
using NotifyNet.Abstractions;
using NotifyNet.Models;
using NotifyNet.Models.Internal;

namespace NotifyNet.Pipeline;

internal sealed class NotificationService : INotificationService
{
    private readonly Channel<NotificationJobContext> _channel;

    public NotificationService(Channel<NotificationJobContext> channel)
    {
        _channel = channel;
    }

    public async Task SendAsync(
        IReadOnlyList<NotificationModel> notifications,
        CancellationToken ct = default)
    {
        // 1. Validate all — throws NotifyNetValidationException if any fail
        NotificationValidator.Validate(notifications);

        // 2. Convert and push each to the in-memory channel
        foreach (var notification in notifications)
        {
            var context = new NotificationJobContext
            {
                NotificationType = notification.NotificationType,
                TenantId         = notification.TenantId,
                ReceiverId       = notification.ReceiverId,
                DirectContact    = notification.DirectContact,
                PayloadJson      = notification.Payload is not null
                                     ? JsonSerializer.Serialize(notification.Payload)
                                     : null,
                Mode             = notification.Mode,
                Delay            = notification.Delay,
                ScheduledAt      = notification.ScheduledAt,
                Priority         = notification.Priority,
                IdempotencyKey   = notification.IdempotencyKey
            };

            await _channel.Writer.WriteAsync(context, ct);
        }
    }
}
