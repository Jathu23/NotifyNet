namespace NotifyNet.EFCore.Entities;

public class NotifyNetSubscription
{
    public Guid    Id               { get; set; } = Guid.NewGuid();

    public string  ReceiverId       { get; set; } = string.Empty;
    public string? TenantId         { get; set; }

    /// <summary>null = applies to all notification types.</summary>
    public int?    NotificationType { get; set; }

    /// <summary>null = applies to all channels.</summary>
    public int?    Channel          { get; set; }

    public bool    IsOptedOut       { get; set; } = true;
    public DateTime UpdatedAt       { get; set; } = DateTime.UtcNow;
}
