namespace NotifyNet.Models.Requests;

public class AddStrategyRequest
{
    /// <summary>null = system default strategy (applies to all tenants).</summary>
    public string? TenantId { get; set; }

    public required int  NotificationType { get; set; }
    public required int  Channel          { get; set; }

    /// <summary>Send order. Lower number = sent first.</summary>
    public required int  Priority         { get; set; }

    public bool IsEnabled { get; set; } = true;
}
