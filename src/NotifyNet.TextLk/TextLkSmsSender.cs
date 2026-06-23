using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotifyNet.Abstractions;
using NotifyNet.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NotifyNet.TextLk;

internal sealed class TextLkSmsSender : ISmsSender
{
    public int Provider => 2; // SmsProvider.TextLk

    private const string ApiUrl = "https://app.text.lk/api/v3/sms/send";

    private readonly TextLkConfig             _default;
    private readonly IHttpClientFactory       _httpFactory;
    private readonly ILogger<TextLkSmsSender> _logger;

    public TextLkSmsSender(
        IOptions<TextLkConfig>        defaultConfig,
        IHttpClientFactory            httpFactory,
        ILogger<TextLkSmsSender>      logger)
    {
        _default     = defaultConfig.Value;
        _httpFactory = httpFactory;
        _logger      = logger;
    }

    public async Task SendAsync(SmsMessage message, string? configJson = null, CancellationToken ct = default)
    {
        var cfg  = ResolveConfig(configJson);
        var http = _httpFactory.CreateClient("NotifyNet.TextLk"); // factory manages lifetime — do NOT dispose

        foreach (var to in message.To)
            await SendOneAsync(http, cfg, to, message.Body, ct);
    }

    private async Task SendOneAsync(
        HttpClient http, TextLkConfig cfg,
        string to, string body, CancellationToken ct)
    {
        var payload = new
        {
            recipient = to,
            sender_id = cfg.SenderId,
            type      = "plain",
            message   = body
        };

        // Per-request message — never mutate DefaultRequestHeaders on a shared client
        using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", cfg.ApiKey.Trim());
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = JsonContent.Create(payload);

        try
        {
            var response     = await http.SendAsync(request, ct);
            var responseBody = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Text.lk HTTP {(int)response.StatusCode}: {responseBody}");

            using var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("status", out var statusEl) &&
                statusEl.GetString() != "success")
            {
                var errMsg = doc.RootElement.TryGetProperty("message", out var msgEl)
                    ? msgEl.GetString()
                    : responseBody;
                throw new Exception($"Text.lk error: {errMsg}");
            }

            _logger.LogInformation("TextLk SMS sent to {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TextLk SMS failed. To={To}", to);
            throw;
        }
    }

    private TextLkConfig ResolveConfig(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return _default;

        try
        {
            var tenant = JsonSerializer.Deserialize<TextLkConfig>(configJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return tenant ?? _default;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize tenant TextLk config — using default.");
            return _default;
        }
    }
}
