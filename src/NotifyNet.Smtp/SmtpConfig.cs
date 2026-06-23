namespace NotifyNet.Smtp;

public class SmtpConfig
{
    public required string Host     { get; set; }
    public int    Port              { get; set; } = 587;
    public required string Username { get; set; }
    public required string Password { get; set; }

    /// <summary>Sender address used when EmailMessage.From is null.</summary>
    public required string FromEmail { get; set; }

    /// <summary>Sender display name used when EmailMessage.FromName is null.</summary>
    public string? FromName { get; set; }

    /// <summary>
    /// true  → force SSL on connect (port 465).
    /// false → STARTTLS negotiated after connect (port 587, default).
    /// </summary>
    public bool UseSsl { get; set; } = false;
}
