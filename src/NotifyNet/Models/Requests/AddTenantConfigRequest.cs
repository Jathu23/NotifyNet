namespace NotifyNet.Models.Requests;

public class AddTenantConfigRequest
{
    /// <summary>null = global default config.</summary>
    public string? TenantId { get; set; }

    public required int    Channel  { get; set; }
    public required int    Provider { get; set; }

    /// <summary>
    /// Provider credentials object.
    /// e.g. new SmtpConfig { Host = "smtp.gmail.com", ... }
    ///      new SendGridConfig { ApiKey = "SG.xxx", ... }
    /// </summary>
    public required object Config { get; set; }
}
