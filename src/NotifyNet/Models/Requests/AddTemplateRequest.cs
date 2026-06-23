namespace NotifyNet.Models.Requests;

public class AddTemplateRequest
{
    /// <summary>null = system/global template (applies to all tenants).</summary>
    public string? TenantId { get; set; }

    public required int    NotificationType { get; set; }
    public required int    Channel          { get; set; }

    /// <summary>Email subject line. Required for Email channel.</summary>
    public string? Subject { get; set; }

    /// <summary>Fluid template body. Use {{ variable_name }} for dynamic data.</summary>
    public required string Body { get; set; }

    public string Language { get; set; } = "en";
}
