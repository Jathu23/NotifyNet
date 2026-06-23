namespace NotifyNet.Exceptions;

/// <summary>
/// Thrown during execution when no provider config is found
/// in DB or appsettings for the given channel and tenantId.
/// This is caught internally — result is logged to NotifyNet_Logs.
/// </summary>
public class NotifyNetConfigNotFoundException : Exception
{
    public string? TenantId { get; }
    public int     Channel  { get; }

    public NotifyNetConfigNotFoundException(string? tenantId, int channel)
        : base($"No config found for Channel={channel}, TenantId={tenantId ?? "null (global)"}.")
    {
        TenantId = tenantId;
        Channel  = channel;
    }
}
