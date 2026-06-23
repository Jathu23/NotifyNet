namespace NotifyNet.Options;

public class NotifyNetOptions
{
    /// <summary>
    /// Automatically run EF Core migrations on app startup.
    /// Default: true. Set false for production if you prefer manual migrations.
    /// </summary>
    public bool AutoMigrate { get; set; } = true;

    /// <summary>
    /// When set, ALL outgoing emails are redirected to this address.
    /// Original recipient is shown in subject prefix: [TEST - original@email.com]
    /// Use in Development/Staging environments.
    /// </summary>
    public string? TestModeEmail { get; private set; }

    /// <summary>Whether test mode is active.</summary>
    public bool IsTestMode => !string.IsNullOrWhiteSpace(TestModeEmail);

    /// <summary>
    /// Capacity of the in-memory channel buffer.
    /// Default: 1000. Increase for high-throughput scenarios.
    /// </summary>
    public int ChannelCapacity { get; set; } = 1000;

    /// <summary>Enable test mode — all emails redirect to a single inbox.</summary>
    public void UseTestMode(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Test mode email cannot be empty.", nameof(email));

        TestModeEmail = email;
    }

    // ─── Unsubscribe ───────────────────────────────────────────
    /// <summary>
    /// Base URL of the unsubscribe endpoint in your app.
    /// e.g. "https://myapp.com/unsubscribe"
    /// When set, {{ unsubscribe_url }} is auto-injected into every email template.
    /// </summary>
    public string? UnsubscribeBaseUrl { get; set; }

    /// <summary>
    /// Secret key for HMAC-SHA256 unsubscribe token signing.
    /// Must be at least 32 characters. Keep this secret.
    /// </summary>
    public string? UnsubscribeSecretKey { get; private set; }

    /// <summary>Configure unsubscribe link generation.</summary>
    public void UseUnsubscribe(string baseUrl, string secretKey)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("UnsubscribeBaseUrl cannot be empty.", nameof(baseUrl));
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
            throw new ArgumentException("UnsubscribeSecretKey must be at least 32 characters.", nameof(secretKey));

        UnsubscribeBaseUrl   = baseUrl.TrimEnd('/');
        UnsubscribeSecretKey = secretKey;
    }

    /// <summary>Whether unsubscribe link generation is configured.</summary>
    public bool IsUnsubscribeConfigured =>
        !string.IsNullOrWhiteSpace(UnsubscribeBaseUrl) &&
        !string.IsNullOrWhiteSpace(UnsubscribeSecretKey);
}
