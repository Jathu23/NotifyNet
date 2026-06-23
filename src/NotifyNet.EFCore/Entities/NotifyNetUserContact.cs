namespace NotifyNet.EFCore.Entities;

/// <summary>
/// Stores one contact point (email, phone, FCM token) for a NotifyNetUser.
/// A user can have multiple contacts of each type; mark one as IsPrimary per type.
/// </summary>
public class NotifyNetUserContact
{
    public Guid    Id          { get; set; } = Guid.NewGuid();

    /// <summary>FK to NotifyNetUser.Id (internal PK, not the external UserId).</summary>
    public Guid    UserId      { get; set; }

    /// <summary>1 = Email, 2 = Phone, 3 = FcmToken (see ContactType enum).</summary>
    public int     ContactType { get; set; }

    /// <summary>The actual email address, phone number, or FCM device token.</summary>
    public string  Value       { get; set; } = string.Empty;

    /// <summary>Primary contact of this type. Used first when resolving recipients.</summary>
    public bool    IsPrimary   { get; set; } = false;

    public bool    IsVerified  { get; set; } = false;
    public bool    IsActive    { get; set; } = true;
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;

    public NotifyNetUser User  { get; set; } = null!;
}
