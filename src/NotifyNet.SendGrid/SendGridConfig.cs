namespace NotifyNet.SendGrid;

public class SendGridConfig
{
    public required string ApiKey { get; set; }

    /// <summary>Sender address used when EmailMessage.From is null.</summary>
    public required string FromEmail { get; set; }

    /// <summary>Sender display name used when EmailMessage.FromName is null.</summary>
    public string? FromName { get; set; }
}
