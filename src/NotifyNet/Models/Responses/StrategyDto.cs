namespace NotifyNet.Models.Responses;

public class StrategyDto
{
    public Guid    Id               { get; set; }
    public string? TenantId         { get; set; }
    public int     NotificationType { get; set; }
    public int     Channel          { get; set; }
    public int     Priority         { get; set; }
    public bool    IsEnabled        { get; set; }
}
