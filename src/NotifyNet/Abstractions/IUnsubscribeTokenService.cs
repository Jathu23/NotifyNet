namespace NotifyNet.Abstractions;

/// <summary>
/// Generates and validates HMAC-signed unsubscribe tokens.
/// Auto-registered when UseUnsubscribe() is configured.
/// </summary>
public interface IUnsubscribeTokenService
{
    /// <summary>
    /// Generates a signed token for the given receiver + tenant + notification type.
    /// Returns the full unsubscribe URL: {UnsubscribeBaseUrl}?token={signedToken}
    /// </summary>
    string GenerateUrl(string receiverId, string? tenantId, int notificationType);

    /// <summary>
    /// Validates a token and returns the claims if valid. Returns null if invalid or tampered.
    /// </summary>
    UnsubscribeTokenClaims? Validate(string token);
}

public class UnsubscribeTokenClaims
{
    public string  ReceiverId       { get; set; } = string.Empty;
    public string? TenantId         { get; set; }
    public int     NotificationType { get; set; }
}
