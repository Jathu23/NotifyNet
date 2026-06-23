namespace NotifyNet.Exceptions;

/// <summary>
/// Thrown during execution when no template is found
/// after exhausting the full fallback chain (tenant → global).
/// This is caught internally — result is logged to NotifyNet_Logs.
/// </summary>
public class NotifyNetTemplateNotFoundException : Exception
{
    public string? TenantId         { get; }
    public int     NotificationType { get; }
    public int     Channel          { get; }

    public NotifyNetTemplateNotFoundException(string? tenantId, int notificationType, int channel)
        : base($"Template not found for Type={notificationType}, Channel={channel}, TenantId={tenantId ?? "null (global)"}.")
    {
        TenantId         = tenantId;
        NotificationType = notificationType;
        Channel          = channel;
    }
}
