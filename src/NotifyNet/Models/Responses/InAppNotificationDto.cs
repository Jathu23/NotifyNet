namespace NotifyNet.Models.Responses;

public class InAppNotificationDto
{
    public Guid      Id               { get; set; }
    public string?   TenantId         { get; set; }
    public string    ReceiverId       { get; set; } = string.Empty;
    public int       NotificationType { get; set; }
    public string?   Title            { get; set; }
    public string    Body             { get; set; } = string.Empty;
    public bool      IsRead           { get; set; }
    public DateTime  CreatedAt        { get; set; }
    public DateTime? ReadAt           { get; set; }
}
