using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotifyNet.Abstractions;
using NotifyNet.Models;
using NotifyNet.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Text.Json;

namespace NotifyNet.SendGrid;

/// <summary>
/// IEmailSender implementation backed by the SendGrid HTTP API.
/// Supports To, CC, BCC, ReplyTo, Attachments.
/// Multi-tenant: pass tenant API key as configJson to override the registered default.
/// Test mode: all emails are redirected to NotifyNetOptions.TestModeEmail.
/// </summary>
internal sealed class SendGridEmailSender : IEmailSender
{
    public int Provider => 2; // EmailProvider.SendGrid

    private readonly SendGridConfig              _default;
    private readonly NotifyNetOptions            _options;
    private readonly ILogger<SendGridEmailSender> _logger;

    public SendGridEmailSender(
        IOptions<SendGridConfig>     defaultConfig,
        IOptions<NotifyNetOptions>   options,
        ILogger<SendGridEmailSender> logger)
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
            ? (IReadOnlyList<string>)[_options.TestModeEmail]
            : message.To;

        var fromAddress = message.From     ?? cfg.FromEmail;
        var fromName    = message.FromName ?? cfg.FromName ?? fromAddress;

        var msg = new SendGridMessage
        {
            From    = new EmailAddress(fromAddress, fromName),
            Subject = message.Subject
        };

        // To
        foreach (var addr in toRecipients)
            msg.AddTo(new EmailAddress(addr));

        // CC (skipped in test mode)
        if (!_options.IsTestMode)
        {
            foreach (var addr in message.Cc)
                msg.AddCc(new EmailAddress(addr));

            foreach (var addr in message.Bcc)
                msg.AddBcc(new EmailAddress(addr));
        }

        // Reply-To
        if (!string.IsNullOrWhiteSpace(message.ReplyTo))
            msg.ReplyTo = new EmailAddress(message.ReplyTo);

        // Body
        if (message.IsHtml)
            msg.HtmlContent = message.Body;
        else
            msg.PlainTextContent = message.Body;

        // Attachments
        foreach (var att in message.Attachments)
        {
            msg.AddAttachment(
                filename:    att.FileName,
                base64Content: Convert.ToBase64String(att.Content),
                type:        att.ContentType,
                disposition: "attachment");
        }

        var client   = new SendGridClient(cfg.ApiKey);
        var response = await client.SendEmailAsync(msg, ct);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation(
                "SendGrid sent. To={Count} CC={Cc} BCC={Bcc} Attachments={Att} Subject={Subject}",
                toRecipients.Count,
                message.Cc.Count,
                message.Bcc.Count,
                message.Attachments.Count,
                message.Subject);
        }
        else
        {
            var body = await response.Body.ReadAsStringAsync(ct);
            _logger.LogError(
                "SendGrid failed. Status={Status} Body={Body} Subject={Subject}",
                (int)response.StatusCode, body, message.Subject);

            throw new HttpRequestException(
                $"SendGrid returned {(int)response.StatusCode}: {body}");
        }
    }

    // ──────────────────────────────────────────────────────────────
    // Helpers
    // ──────────────────────────────────────────────────────────────

    private SendGridConfig ResolveConfig(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return _default;

        try
        {
            var tenant = JsonSerializer.Deserialize<SendGridConfig>(configJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return tenant ?? _default;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize tenant SendGrid config JSON — using default.");
            return _default;
        }
    }
}
