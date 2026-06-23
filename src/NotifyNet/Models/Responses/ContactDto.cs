namespace NotifyNet.Models.Responses;

public class ContactDto
{
    public Guid    Id          { get; set; }
    public int     ContactType { get; set; }
    public string  Value       { get; set; } = string.Empty;
    public bool    IsPrimary   { get; set; }
    public bool    IsVerified  { get; set; }
    public bool    IsActive    { get; set; }
}
