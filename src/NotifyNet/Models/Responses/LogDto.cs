namespace NotifyNet.Models.Responses;

public class LogDto
{
    public Guid     Id               { get; set; }
    public string?  JobId            { get; set; }
    public string?  TenantId         { get; set; }
    public string?  ReceiverId       { get; set; }
    public int      NotificationType { get; set; }
    public int      Channel          { get; set; }
    public int      Provider         { get; set; }
    public int      Status           { get; set; }
    public int      RetryCount       { get; set; }
    public string?  ErrorMessage     { get; set; }
    public DateTime? SentAt          { get; set; }
    public DateTime CreatedAt        { get; set; }
}
