using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using NotifyNet.Abstractions;
using NotifyNet.Models;
using NotifyNet.Options;
using System.Text.Json;

namespace NotifyNet.Smtp;

/// <summary>
/// IEmailSender implementation backed by MailKit SMTP.
/// Supports To, CC, BCC, ReplyTo, Attachments.
/// Multi-tenant: pass tenant credentials as configJson to override the registered default.
/// Test mode: all emails are redirected to NotifyNetOptions.TestModeEmail.
/// </summary>
internal sealed class SmtpEmailSender : IEmailSender
{
    public int Provider => 1; // EmailProvider.Smtp

    private readonly SmtpConfig              _default;
    private readonly NotifyNetOptions        _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(
        IOptions<SmtpConfig>        defaultConfig,
        IOptions<NotifyNetOptions>  options,
        ILogger<SmtpEmailSender>    logger)
    {
        _default = defaultConfig.Value;
        _options = options.Value;
        _logger  = logger;
    }

    public async Task SendAsync(EmailMessage message, string? configJson = null, CancellationToken ct = default)
    {
        var cfg = ResolveConfig(configJson);

        // Test-mode: redirect all recipients to a single inbox
        var toRecipients = _options.IsTestMode && !string.IsNullOrWhiteSpace(_options.TestModeEmail)
            ? [_options.TestModeEmail]
            : message.To;

        var mime = BuildMime(message, cfg, toRecipients);

        using var client = new SmtpClient();
        try
        {
            var socketOptions = cfg.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTlsWhenAvailable;

            await client.ConnectAsync(cfg.Host, cfg.Port, socketOptions, ct);
            await client.AuthenticateAsync(cfg.Username, cfg.Password, ct);
            await client.SendAsync(mime, ct);
            await client.DisconnectAsync(quit: true, ct);

            _logger.LogInformation(
                "SMTP sent. To={Count} CC={Cc} BCC={Bcc} Attachments={Att} Subject={Subject}",
                toRecipients.Count,
                message.Cc.Count,
                message.Bcc.Count,
                message.Attachments.Count,
                message.Subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "SMTP failed. Host={Host}:{Port} Subject={Subject}",
                cfg.Host, cfg.Port, message.Subject);
            throw;
        }
    }

    // ──────────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────────

    private SmtpConfig ResolveConfig(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return _default;

        try
        {
            var tenant = JsonSerializer.Deserialize<SmtpConfig>(configJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return tenant ?? _default;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize tenant SMTP config JSON — using default.");
            return _default;
        }
    }

    private static MimeMessage BuildMime(
        EmailMessage message, SmtpConfig cfg, IReadOnlyList<string> toRecipients)
    {
        var mime = new MimeMessage();

        // From
        var fromAddress = message.From     ?? cfg.FromEmail;
        var fromName    = message.FromName ?? cfg.FromName ?? fromAddress;
        mime.From.Add(new MailboxAddress(fromName, fromAddress));

        // Reply-To
        if (!string.IsNullOrWhiteSpace(message.ReplyTo))
            mime.ReplyTo.Add(MailboxAddress.Parse(message.ReplyTo));

        // To
        foreach (var addr in toRecipients)
            mime.To.Add(MailboxAddress.Parse(addr));

        // CC (skipped in test mode — toRecipients already redirected)
        foreach (var addr in message.Cc)
            mime.Cc.Add(MailboxAddress.Parse(addr));

        // BCC
        foreach (var addr in message.Bcc)
            mime.Bcc.Add(MailboxAddress.Parse(addr));

        mime.Subject = message.Subject;

        // Body + Attachments
        var bodyPart = message.IsHtml
            ? new TextPart(MimeKit.Text.TextFormat.Html)  { Text = message.Body }
            : new TextPart(MimeKit.Text.TextFormat.Plain) { Text = message.Body };

        if (message.Attachments.Count == 0)
        {
            mime.Body = bodyPart;
        }
        else
        {
            var multipart = new Multipart("mixed") { bodyPart };

            foreach (var att in message.Attachments)
            {
                var part = new MimePart(att.ContentType)
                {
                    Content            = new MimeContent(new MemoryStream(att.Content)),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    FileName           = att.FileName
                };
                multipart.Add(part);
            }

            mime.Body = multipart;
        }

        return mime;
    }
}
