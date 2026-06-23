using NotifyNet.Enums;

namespace NotifyNet.Models.Internal;

/// <summary>
/// Internal serializable model passed through the pipeline.
/// Created from NotificationModel after validation.
/// Payload is stored as JSON string for Hangfire serialization compatibility.
/// </summary>
public class NotificationJobContext
{
    public required int                NotificationType { get; set; }
    public string?                     TenantId         { get; set; }
    public string?                     ReceiverId       { get; set; }
    public DirectContact?              DirectContact    { get; set; }

    /// <summary>Payload serialized to JSON. Deserialized in execution engine.</summary>
    public string?                     PayloadJson      { get; set; }

    public NotificationMode            Mode             { get; set; }
    public TimeSpan?                   Delay            { get; set; }
    public DateTimeOffset?             ScheduledAt      { get; set; }
    public NotificationPriority        Priority         { get; set; }
    public string?                     IdempotencyKey   { get; set; }
}
