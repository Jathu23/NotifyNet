namespace NotifyNet.Models.Responses;

public class UserDto
{
    public Guid    Id          { get; set; }
    public string  UserId      { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public bool    IsActive    { get; set; }
    public DateTime CreatedAt  { get; set; }
    public DateTime UpdatedAt  { get; set; }
    public List<ContactDto> Contacts { get; set; } = [];
}
