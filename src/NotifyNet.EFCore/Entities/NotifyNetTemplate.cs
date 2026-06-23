namespace NotifyNet.EFCore.Entities;

public class NotifyNetTemplate
{
    public Guid    Id               { get; set; } = Guid.NewGuid();
    public string? TenantId         { get; set; }
    public int     NotificationType { get; set; }
    public int     Channel          { get; set; }
    public string? Subject          { get; set; }
    public string  Body             { get; set; } = string.Empty;
    public string  Language         { get; set; } = "en";
    public bool    IsActive         { get; set; } = true;
    public DateTime CreatedAt       { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt       { get; set; } = DateTime.UtcNow;
}
