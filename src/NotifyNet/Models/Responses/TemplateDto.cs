namespace NotifyNet.Models.Responses;

public class TemplateDto
{
    public Guid    Id               { get; set; }
    public string? TenantId         { get; set; }
    public int     NotificationType { get; set; }
    public int     Channel          { get; set; }
    public string? Subject          { get; set; }
    public string  Body             { get; set; } = string.Empty;
    public string  Language         { get; set; } = "en";
    public bool    IsActive         { get; set; }
    public DateTime CreatedAt       { get; set; }
    public DateTime UpdatedAt       { get; set; }
}
