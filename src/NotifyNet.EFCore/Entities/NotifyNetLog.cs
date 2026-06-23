namespace NotifyNet.EFCore.Entities;

public class NotifyNetLog
{
    public Guid     Id               { get; set; } = Guid.NewGuid();

    /// <summary>Hangfire job ID. Null when Mode = Immediate.</summary>
    public string?  JobId            { get; set; }

    /// <summary>Caller-supplied idempotency key. Checked before sending to prevent duplicates.</summary>
    public string?  IdempotencyKey   { get; set; }

    public string?  TenantId         { get; set; }
    public string?  ReceiverId       { get; set; }
    public int      NotificationType { get; set; }
    public int      Channel          { get; set; }
    public int      Provider         { get; set; }
    public int      Status           { get; set; }
    public int      RetryCount       { get; set; } = 0;
    public string?  ErrorMessage     { get; set; }

    /// <summary>
    /// Optional note written by the pipeline (e.g. "TestMode: redirected to test@example.com").
    /// </summary>
    public string?  Note             { get; set; }

    public DateTime? SentAt          { get; set; }
    public DateTime CreatedAt        { get; set; } = DateTime.UtcNow;
}
