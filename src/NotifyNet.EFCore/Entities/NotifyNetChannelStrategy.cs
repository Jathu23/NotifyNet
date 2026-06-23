namespace NotifyNet.EFCore.Entities;

public class NotifyNetChannelStrategy
{
    public Guid    Id               { get; set; } = Guid.NewGuid();
    public string? TenantId         { get; set; }
    public int     NotificationType { get; set; }
    public int     Channel          { get; set; }
    public bool    IsEnabled        { get; set; } = true;
    public int     Priority         { get; set; }
}
