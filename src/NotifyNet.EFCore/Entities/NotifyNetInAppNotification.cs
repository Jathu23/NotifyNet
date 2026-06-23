namespace NotifyNet.EFCore.Entities;

public class NotifyNetInAppNotification
{
    public Guid      Id               { get; set; } = Guid.NewGuid();
    public string?   TenantId         { get; set; }
    public string    ReceiverId       { get; set; } = string.Empty;
    public int       NotificationType { get; set; }
    public string?   Title            { get; set; }
    public string    Body             { get; set; } = string.Empty;
    public bool      IsRead           { get; set; } = false;
    public DateTime  CreatedAt        { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt           { get; set; }
}
