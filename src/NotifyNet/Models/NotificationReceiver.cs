namespace NotifyNet.Models;

/// <summary>
/// Resolved contact details for a receiver.
/// Returned by IReceiverResolver.ResolveAsync().
/// </summary>
public class NotificationReceiver
{
    public List<string> Emails    { get; set; } = [];
    public List<string> Phones    { get; set; } = [];  // Phase 2
    public List<string> FcmTokens { get; set; } = [];  // Phase 2
}
