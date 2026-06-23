namespace NotifyNet.Models.Requests;

public class AddContactRequest
{
    /// <summary>1 = Email, 2 = Phone, 3 = FcmToken.</summary>
    public required int    ContactType { get; set; }

    /// <summary>The email address, phone number, or FCM device token.</summary>
    public required string Value       { get; set; }

    public bool IsPrimary  { get; set; } = false;
    public bool IsVerified { get; set; } = false;
}
