namespace NotifyNet.Models.Responses;

public class SubscriptionDto
{
    public string  ReceiverId       { get; set; } = string.Empty;
    public string? TenantId         { get; set; }
    public int?    NotificationType { get; set; }
    public int?    Channel          { get; set; }
    public bool    IsOptedOut       { get; set; }
    public DateTime UpdatedAt       { get; set; }
}
