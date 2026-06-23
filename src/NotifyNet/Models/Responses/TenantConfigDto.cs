namespace NotifyNet.Models.Responses;

public class TenantConfigDto
{
    public Guid    Id        { get; set; }
    public string? TenantId  { get; set; }
    public int     Channel   { get; set; }
    public int     Provider  { get; set; }
    public bool    IsActive  { get; set; }
    public DateTime CreatedAt { get; set; }
}
