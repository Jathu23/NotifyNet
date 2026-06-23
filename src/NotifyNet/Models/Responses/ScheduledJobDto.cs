namespace NotifyNet.Models.Responses;

public class ScheduledJobDto
{
    /// <summary>Hangfire job ID — use this to cancel.</summary>
    public string         JobId            { get; set; } = string.Empty;
    public string?        ReceiverId       { get; set; }
    public int            NotificationType { get; set; }
    public string?        TenantId         { get; set; }
    public DateTimeOffset ScheduledAt      { get; set; }
    public string         Queue            { get; set; } = string.Empty;
}
