namespace NotifyNet.Models.Requests;

public class LogQuery
{
    public string?   TenantId         { get; set; }
    public string?   ReceiverId       { get; set; }
    public int?      NotificationType { get; set; }
    public int?      Channel          { get; set; }
    public int?      Status           { get; set; }
    public DateTime? From             { get; set; }
    public DateTime? To               { get; set; }
    public int       Page             { get; set; } = 1;
    public int       PageSize         { get; set; } = 20;
}
