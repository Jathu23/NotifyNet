using Fluid;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NotifyNet.Abstractions;
using NotifyNet.EFCore.Context;
using NotifyNet.EFCore.Entities;
using NotifyNet.Enums;
using NotifyNet.Models;
using NotifyNet.Models.Internal;
using NotifyNet.Options;
using System.Text.Json;

namespace NotifyNet.EFCore.Services;

/// <summary>
/// Core execution engine.
///
/// For each notification job context:
///   1. Determine which channels to send on (from strategy table, or the explicit channel param).
///   2. Resolve recipient contacts:
///        a. DirectContact (highest priority — explicit emails in NotificationModel)
///        b. NotifyNet_Users table lookup by ReceiverId + TenantId (built-in; no extra code needed)
///        c. IReceiverResolver (optional custom implementation in host app)
///   3. Check subscription / opt-out status.
///   4. Look up the Liquid template (tenant-specific → global fallback).
///   5. Render subject + body with Fluid (Liquid).
///   6. Look up provider config (tenant-specific; null = use appsettings default).
///   7. Dispatch to IEmailSender.
///   8. Write a log row.
/// </summary>
internal sealed class NotificationExecutor : INotificationExecutor
{
    private readonly NotifyNetDbContext            _db;
    private readonly IEmailSender                  _emailSender;
    private readonly ISmsSender?                   _smsSender;    // optional — registered via UseTextLk() etc.
    private readonly IInAppSender                  _inAppSender;
    private readonly NotifyNetOptions              _options;
    private readonly IUnsubscribeTokenService?     _unsubscribe;  // optional — only when configured
    private readonly IReceiverResolver?            _resolver;     // optional — custom host-app lookup
    private readonly ILogger<NotificationExecutor> _logger;

    private static readonly FluidParser _fluidParser = new();

    public NotificationExecutor(
        NotifyNetDbContext             db,
        IEmailSender                   emailSender,
        IInAppSender                   inAppSender,
        NotifyNetOptions               options,
        ILogger<NotificationExecutor>  logger,
        ISmsSender?                    smsSender   = null,
        IUnsubscribeTokenService?      unsubscribe = null,
        IReceiverResolver?             resolver    = null)
    {
        _db          = db;
        _emailSender = emailSender;
        _inAppSender = inAppSender;
        _smsSender   = smsSender;
        _options     = options;
        _unsubscribe = unsubscribe;
        _logger      = logger;
        _resolver    = resolver;
    }

    public async Task ExecuteAsync(NotificationJobContext context, int channel, CancellationToken ct = default)
    {
        // Determine channels to process
        var channels = channel > 0
            ? [channel]
            : await GetActiveChannelsAsync(context.NotificationType, context.TenantId, ct);

        foreach (var ch in channels)
            await ExecuteChannelAsync(context, ch, ct);
    }

    // ──────────────────────────────────────────────────────────────
    // Per-channel execution
    // ──────────────────────────────────────────────────────────────

    private async Task ExecuteChannelAsync(NotificationJobContext context, int ch, CancellationToken ct)
    {
        // Idempotency check — skip if already sent with same key
        if (!string.IsNullOrWhiteSpace(context.IdempotencyKey))
        {
            var alreadySent = await _db.Logs.AnyAsync(l =>
                l.IdempotencyKey == context.IdempotencyKey &&
                l.Channel        == ch                     &&
                l.Status         == (int)NotificationStatus.Sent, ct);

            if (alreadySent)
            {
                _logger.LogInformation(
                    "NotifyNet: Skipping duplicate — IdempotencyKey={Key} Channel={Ch} already sent.",
                    context.IdempotencyKey, ch);
                return;
            }
        }

        string? errorMessage = null;
        string? note         = null;
        var     status       = NotificationStatus.Sent;

        try
        {
            // 2. Subscription / opt-out check
            if (!string.IsNullOrWhiteSpace(context.ReceiverId))
            {
                var optedOut = await IsOptedOutAsync(context.ReceiverId, context.TenantId,
                    context.NotificationType, ch, ct);

                if (optedOut)
                {
                    _logger.LogInformation(
                        "Receiver {ReceiverId} opted out. NotificationType={Type} Channel={Ch}.",
                        context.ReceiverId, context.NotificationType, ch);
                    return;
                }
            }

            // 3. Fetch template
            var template = await ResolveTemplateAsync(context.NotificationType, ch, context.TenantId, ct);

            // 4. Render template with Fluid
            var unsubscribeUrl = _unsubscribe is not null && !string.IsNullOrWhiteSpace(context.ReceiverId)
                ? _unsubscribe.GenerateUrl(context.ReceiverId, context.TenantId, context.NotificationType)
                : null;

            var (subject, body) = await RenderAsync(template, context.PayloadJson, unsubscribeUrl);

            // 5. Resolve provider config (null → use appsettings default)
            var configJson = await ResolveConfigJsonAsync(context.TenantId, ch, ct);

            // 6. Dispatch to the correct channel sender
            if (ch == 1) // Email
            {
                var emails = await ResolveEmailsAsync(context, ct);
                if (emails.Count == 0)
                {
                    _logger.LogWarning(
                        "No email recipients for NotificationType={Type} TenantId={Tenant}. Skipping.",
                        context.NotificationType, context.TenantId);
                    return;
                }

                if (_options.IsTestMode)
                {
                    var originalTo = string.Join(", ", emails);
                    note = $"TestMode: redirected from [{originalTo}] to [{_options.TestModeEmail}]";
                }

                await _emailSender.SendAsync(new EmailMessage
                {
                    To      = emails,
                    Subject = subject,
                    Body    = body,
                    IsHtml  = true
                }, configJson, ct);
            }
            else if (ch == 2) // SMS
            {
                if (_smsSender is null)
                    throw new InvalidOperationException(
                        "SMS channel requested but no ISmsSender registered. Call UseTextLk() or another SMS provider.");

                var phones = await ResolvePhonesAsync(context, ct);
                if (phones.Count == 0)
                {
                    _logger.LogWarning(
                        "No phone recipients for NotificationType={Type} TenantId={Tenant}. Skipping.",
                        context.NotificationType, context.TenantId);
                    return;
                }

                await _smsSender.SendAsync(new SmsMessage
                {
                    To   = phones,
                    Body = body
                }, configJson, ct);
            }
            else if (ch == 4) // InApp
            {
                if (string.IsNullOrWhiteSpace(context.ReceiverId))
                {
                    _logger.LogWarning(
                        "InApp channel requires ReceiverId. NotificationType={Type}. Skipping.",
                        context.NotificationType);
                    return;
                }

                await _inAppSender.SendAsync(new InAppMessage
                {
                    ReceiverId       = context.ReceiverId,
                    TenantId         = context.TenantId,
                    NotificationType = context.NotificationType,
                    Title            = subject,
                    Body             = body
                }, ct);
            }
            else
            {
                _logger.LogWarning(
                    "Channel={Ch} has no sender registered. Skipping.", ch);
                return;
            }
        }
        catch (Exception ex)
        {
            status       = NotificationStatus.Failed;
            errorMessage = ex.Message;
            _logger.LogError(ex,
                "Notification failed. NotificationType={Type} Channel={Ch} TenantId={Tenant}",
                context.NotificationType, ch, context.TenantId);
            throw;
        }
        finally
        {
            await WriteLogAsync(context, ch, status, errorMessage, note, ct);
        }
    }

    // ──────────────────────────────────────────────────────────────
    // Strategy lookup
    // ──────────────────────────────────────────────────────────────

    private async Task<List<int>> GetActiveChannelsAsync(int notificationType, string? tenantId, CancellationToken ct)
    {
        return await _db.ChannelStrategies
            .Where(s => s.NotificationType == notificationType
                     && s.TenantId == tenantId
                     && s.IsEnabled)
            .OrderBy(s => s.Priority)
            .Select(s => s.Channel)
            .Distinct()
            .ToListAsync(ct);
    }

    // ──────────────────────────────────────────────────────────────
    // Receiver resolution
    // ──────────────────────────────────────────────────────────────

    private async Task<List<string>> ResolveEmailsAsync(NotificationJobContext context, CancellationToken ct)
    {
        // 1. DirectContact — explicit list provided by the caller (highest priority)
        if (context.DirectContact?.Emails is { Count: > 0 } directEmails)
            return directEmails;

        if (!string.IsNullOrWhiteSpace(context.ReceiverId))
        {
            // 2. NotifyNet_Users table — built-in lookup; no IReceiverResolver needed
            var builtInEmails = await ResolveEmailsFromUsersTableAsync(context.ReceiverId, ct);

            if (builtInEmails.Count > 0)
                return builtInEmails;

            // 3. Custom IReceiverResolver registered by the host app
            if (_resolver is not null)
            {
                var receiver = await _resolver.ResolveAsync(context.ReceiverId, context.TenantId);
                return receiver.Emails;
            }

            _logger.LogWarning(
                "NotifyNet: No contact found for ReceiverId={ReceiverId} TenantId={TenantId}. " +
                "Add the user via INotifyNetUserService.AddAsync() or register an IReceiverResolver.",
                context.ReceiverId, context.TenantId);
        }

        return [];
    }

    private async Task<List<string>> ResolveEmailsFromUsersTableAsync(
        string receiverId, CancellationToken ct)
    {
        // ContactType 1 = Email; IsPrimary first, then all active emails
        return await _db.UserContacts
            .Where(c =>
                c.User.UserId  == receiverId &&
                c.User.IsActive              &&
                c.ContactType  == 1          && // Email
                c.IsActive)
            .OrderByDescending(c => c.IsPrimary)
            .Select(c => c.Value)
            .ToListAsync(ct);
    }

    private async Task<List<string>> ResolvePhonesAsync(
        NotificationJobContext context, CancellationToken ct)
    {
        if (context.DirectContact?.Phones is { Count: > 0 } directPhones)
            return directPhones;

        if (!string.IsNullOrWhiteSpace(context.ReceiverId))
        {
            var phones = await _db.UserContacts
                .Where(c =>
                    c.User.UserId  == context.ReceiverId &&
                    c.User.IsActive                      &&
                    c.ContactType  == 2                  && // Phone
                    c.IsActive)
                .OrderByDescending(c => c.IsPrimary)
                .Select(c => c.Value)
                .ToListAsync(ct);

            if (phones.Count > 0) return phones;

            if (_resolver is not null)
            {
                var receiver = await _resolver.ResolveAsync(context.ReceiverId, context.TenantId);
                return receiver.Phones;
            }

            _logger.LogWarning(
                "NotifyNet: No phone contact found for ReceiverId={ReceiverId}.",
                context.ReceiverId);
        }

        return [];
    }

    // ──────────────────────────────────────────────────────────────
    // Subscription / opt-out
    // ──────────────────────────────────────────────────────────────

    private async Task<bool> IsOptedOutAsync(
        string receiverId, string? tenantId,
        int notificationType, int channel, CancellationToken ct)
    {
        // Check from most-specific to least-specific:
        //   (receiverId, tenantId, notificationType, channel)
        //   (receiverId, tenantId, notificationType, null)
        //   (receiverId, tenantId, null, channel)
        //   (receiverId, tenantId, null, null)
        return await _db.Subscriptions.AnyAsync(s =>
            s.ReceiverId == receiverId
         && s.TenantId   == tenantId
         && s.IsOptedOut
         && (s.NotificationType == null || s.NotificationType == notificationType)
         && (s.Channel          == null || s.Channel          == channel), ct);
    }

    // ──────────────────────────────────────────────────────────────
    // Template resolution
    // ──────────────────────────────────────────────────────────────

    private async Task<NotifyNetTemplate> ResolveTemplateAsync(
        int notificationType, int channel, string? tenantId, CancellationToken ct)
    {
        // Tenant-specific template first
        if (tenantId != null)
        {
            var tenant = await _db.Templates.FirstOrDefaultAsync(t =>
                t.NotificationType == notificationType
             && t.Channel          == channel
             && t.TenantId         == tenantId
             && t.IsActive, ct);

            if (tenant != null) return tenant;
        }

        // Global fallback (TenantId = null)
        var global = await _db.Templates.FirstOrDefaultAsync(t =>
            t.NotificationType == notificationType
         && t.Channel          == channel
         && t.TenantId         == null
         && t.IsActive, ct);

        if (global != null) return global;

        // Neither found — log + throw
        _logger.LogError(
            "Template not found. NotificationType={Type} Channel={Ch} TenantId={Tenant}",
            notificationType, channel, tenantId);

        throw new Exceptions.NotifyNetTemplateNotFoundException(tenantId, notificationType, channel);
    }

    // ──────────────────────────────────────────────────────────────
    // Template rendering (Fluid / Liquid)
    // ──────────────────────────────────────────────────────────────

    private static async Task<(string subject, string body)> RenderAsync(
        NotifyNetTemplate template, string? payloadJson, string? unsubscribeUrl = null)
    {
        // Parse payload into a dictionary so Fluid can access all keys
        Dictionary<string, object?> model = [];

        if (!string.IsNullOrWhiteSpace(payloadJson))
        {
            try
            {
                var doc = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(payloadJson);
                if (doc != null)
                {
                    foreach (var kv in doc)
                        model[kv.Key] = UnwrapJsonElement(kv.Value);
                }
            }
            catch (JsonException)
            {
                // Payload is not a JSON object — make it available as {{ payload }}
                model["payload"] = payloadJson;
            }
        }

        // Auto-inject unsubscribe_url if available
        if (unsubscribeUrl is not null)
            model["unsubscribe_url"] = unsubscribeUrl;

        var options = new TemplateOptions();
        options.MemberAccessStrategy.Register<Dictionary<string, object?>, object?>((dict, name) =>
            dict.TryGetValue(name, out var v) ? v : null);

        var subject = template.Subject ?? string.Empty;
        if (_fluidParser.TryParse(subject, out var subjectTpl, out var subjectErr))
        {
            var ctx = new TemplateContext(model, options);
            subject = await subjectTpl.RenderAsync(ctx);
        }

        if (_fluidParser.TryParse(template.Body, out var bodyTpl, out var bodyErr))
        {
            var ctx = new TemplateContext(model, options);
            return (subject, await bodyTpl.RenderAsync(ctx));
        }

        // Body parse failed — log and use raw body
        return (subject, template.Body);
    }

    private static object? UnwrapJsonElement(JsonElement el) => el.ValueKind switch
    {
        JsonValueKind.String  => el.GetString(),
        JsonValueKind.Number  => el.TryGetInt64(out var i) ? i : el.GetDouble(),
        JsonValueKind.True    => true,
        JsonValueKind.False   => false,
        JsonValueKind.Null    => null,
        _                     => el.GetRawText()
    };

    // ──────────────────────────────────────────────────────────────
    // Config resolution
    // ──────────────────────────────────────────────────────────────

    private async Task<string?> ResolveConfigJsonAsync(string? tenantId, int channel, CancellationToken ct)
    {
        if (tenantId is null) return null;

        var config = await _db.TenantConfigs.FirstOrDefaultAsync(c =>
            c.TenantId == tenantId
         && c.Channel  == channel
         && c.IsActive, ct);

        return config?.ConfigJson;
    }

    // ──────────────────────────────────────────────────────────────
    // Logging
    // ──────────────────────────────────────────────────────────────

    private async Task WriteLogAsync(
        NotificationJobContext context, int channel,
        NotificationStatus status, string? error, string? note, CancellationToken ct)
    {
        try
        {
            _db.Logs.Add(new NotifyNetLog
            {
                TenantId         = context.TenantId,
                ReceiverId       = context.ReceiverId,
                NotificationType = context.NotificationType,
                Channel          = channel,
                Provider         = channel switch
                {
                    2 => _smsSender?.Provider ?? 0,
                    4 => 0, // InApp — no external provider
                    _ => _emailSender.Provider
                },
                Status           = (int)status,
                IdempotencyKey   = context.IdempotencyKey,
                ErrorMessage     = error,
                Note             = note,
                SentAt           = status == NotificationStatus.Sent ? DateTime.UtcNow : null
            });
            await _db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            // Log write failure must never crash the caller
            _logger.LogError(ex, "Failed to write notification log.");
        }
    }
}
