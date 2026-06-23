namespace NotifyNet.EFCore.Entities;

/// <summary>
/// Stores basic user identity so the host app does NOT need to implement IReceiverResolver.
/// UserId is the external identifier — the app's own user/customer ID (string GUID or any format).
/// </summary>
public class NotifyNetUser
{
    public Guid    Id          { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The host application's user ID — globally unique across the system.
    /// Same value used as ReceiverId in NotificationModel.
    /// </summary>
    public string  UserId      { get; set; } = string.Empty;

    /// <summary>Optional display name for template rendering: {{ display_name }}</summary>
    public string? DisplayName { get; set; }

    public bool    IsActive    { get; set; } = true;
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt  { get; set; } = DateTime.UtcNow;

    public ICollection<NotifyNetUserContact> Contacts { get; set; } = [];
}
