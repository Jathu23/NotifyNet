namespace NotifyNet.Models;

/// <summary>
/// Direct contact details for a recipient.
/// When set, IReceiverResolver is skipped.
/// Supports multiple emails, phones and device tokens (multi-device users).
/// </summary>
public class DirectContact
{
    public List<string> Emails    { get; set; } = [];
    public List<string> Phones    { get; set; } = [];  // Phase 2
    public List<string> FcmTokens { get; set; } = [];  // Phase 2
}
