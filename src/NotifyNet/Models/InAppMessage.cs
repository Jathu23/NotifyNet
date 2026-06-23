namespace NotifyNet.Models;

public class InAppMessage
{
    public string  ReceiverId       { get; set; } = string.Empty;
    public string? TenantId         { get; set; }
    public int     NotificationType { get; set; }
    public string? Title            { get; set; }
    public string  Body             { get; set; } = string.Empty;
}
