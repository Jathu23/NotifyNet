using NotifyNet.Enums;

namespace NotifyNet.Models;

public class NotificationModel
{
    // ─── WHO (at least one required) ──────────────────────────
    /// <summary>User ID — package resolves email/phone/fcm via IReceiverResolver.</summary>
    public string? ReceiverId { get; set; }

    /// <summary>Pass contact details directly — resolver is skipped when this is set.</summary>
    public DirectContact? DirectContact { get; set; }

    // ─── WHAT ─────────────────────────────────────────────────
    /// <summary>
    /// User-defined notification type as int.
    /// Cast your own enum: (int)MyNotificationType.BookingConfirmed
    /// </summary>
    public required int NotificationType { get; set; }

    /// <summary>
    /// Dynamic data for Fluid template binding.
    /// Pass an anonymous object: new { customer_name = "Arun", date = "Jan 10" }
    /// </summary>
    public object? Payload { get; set; }

    // ─── CONTEXT ──────────────────────────────────────────────
    /// <summary>
    /// Tenant/Business ID — used to fetch tenant-specific templates and configs.
    /// null = single-tenant mode, uses default config from appsettings.
    /// </summary>
    public string? TenantId { get; set; }

    // ─── WHEN ─────────────────────────────────────────────────
    /// <summary>Timing mode. Default is Immediate.</summary>
    public NotificationMode Mode { get; set; } = NotificationMode.Immediate;

    /// <summary>Used when Mode = Delay. e.g. TimeSpan.FromMinutes(30)</summary>
    public TimeSpan? Delay { get; set; }

    /// <summary>Used when Mode = Scheduled. Exact time to send.</summary>
    public DateTimeOffset? ScheduledAt { get; set; }

    // ─── OPTIONS ──────────────────────────────────────────────
    /// <summary>Maps to Hangfire queue. Default is Normal.</summary>
    public NotificationPriority Priority { get; set; } = NotificationPriority.Normal;

    /// <summary>
    /// Optional. If set, prevents duplicate delivery — a notification with the same
    /// IdempotencyKey that was already sent successfully will be silently skipped.
    /// Use to guard against retry storms or accidental double-clicks.
    /// e.g. $"booking-confirm-{bookingId}"
    /// </summary>
    public string? IdempotencyKey { get; set; }
}
