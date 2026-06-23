using NotifyNet.Models;

namespace NotifyNet.Abstractions;

/// <summary>
/// Sends an email message.
/// Implemented in NotifyNet.Smtp and NotifyNet.SendGrid.
/// </summary>
internal interface IEmailSender
{
    /// <summary>
    /// Integer identifier for this provider (maps to <c>EmailProvider</c> enum).
    /// SMTP = 1, SendGrid = 2.
    /// Used when writing the Provider column in NotifyNet_Logs.
    /// </summary>
    int Provider { get; }

    /// <param name="message">Email content and recipients.</param>
    /// <param name="configJson">
    /// Optional tenant-specific provider credentials (JSON).
    /// When null, the default config from appsettings is used.
    /// </param>
    Task SendAsync(EmailMessage message, string? configJson = null, CancellationToken ct = default);
}
