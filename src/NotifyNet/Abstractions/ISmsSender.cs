using NotifyNet.Models;

namespace NotifyNet.Abstractions;

/// <summary>
/// Sends an SMS message.
/// Implemented in provider packages: NotifyNet.TextLk, NotifyNet.Twilio, etc.
/// </summary>
internal interface ISmsSender
{
    /// <summary>
    /// Integer identifier for this provider (maps to <c>SmsProvider</c> enum).
    /// TextLk = 2, Twilio = 1.
    /// Used when writing the Provider column in NotifyNet_Logs.
    /// </summary>
    int Provider { get; }

    /// <param name="message">SMS content and recipients.</param>
    /// <param name="configJson">
    /// Optional tenant-specific provider credentials (JSON).
    /// When null, the default config from appsettings is used.
    /// </param>
    Task SendAsync(SmsMessage message, string? configJson = null, CancellationToken ct = default);
}
