namespace NotifyNet.EFCore.Entities;

public class NotifyNetTenantConfig
{
    public Guid    Id         { get; set; } = Guid.NewGuid();
    public string? TenantId   { get; set; }
    public int     Channel    { get; set; }
    public int     Provider   { get; set; }

    /// <summary>Provider credentials serialized as JSON. Encrypted at rest recommended.</summary>
    public string  ConfigJson { get; set; } = string.Empty;

    public bool    IsActive   { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
