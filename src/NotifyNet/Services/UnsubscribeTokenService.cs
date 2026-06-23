using Microsoft.Extensions.Options;
using NotifyNet.Abstractions;
using NotifyNet.Options;
using System.Security.Cryptography;
using System.Text;

namespace NotifyNet.Services;

/// <summary>
/// HMAC-SHA256 signed unsubscribe token.
/// Token format: base64url(payload) + "." + base64url(hmac)
/// Payload: "{receiverId}|{tenantId}|{notificationType}|{utcTicks}"
/// tenantId is stored as empty string when null.
/// </summary>
internal sealed class UnsubscribeTokenService : IUnsubscribeTokenService
{
    private readonly NotifyNetOptions _options;

    public UnsubscribeTokenService(IOptions<NotifyNetOptions> options)
    {
        _options = options.Value;
    }

    public string GenerateUrl(string receiverId, string? tenantId, int notificationType)
    {
        var payload     = $"{receiverId}|{tenantId ?? string.Empty}|{notificationType}|{DateTime.UtcNow.Ticks}";
        var payloadBytes = Encoding.UTF8.GetBytes(payload);
        var keyBytes     = Encoding.UTF8.GetBytes(_options.UnsubscribeSecretKey!);

        using var hmac  = new HMACSHA256(keyBytes);
        var signature   = hmac.ComputeHash(payloadBytes);

        var token = $"{Base64UrlEncode(payloadBytes)}.{Base64UrlEncode(signature)}";
        return $"{_options.UnsubscribeBaseUrl}?token={Uri.EscapeDataString(token)}";
    }

    public UnsubscribeTokenClaims? Validate(string token)
    {
        try
        {
            var dotIndex = token.LastIndexOf('.');
            if (dotIndex < 0) return null;

            var payloadEncoded   = token[..dotIndex];
            var signatureEncoded = token[(dotIndex + 1)..];

            var payloadBytes   = Base64UrlDecode(payloadEncoded);
            var givenSignature = Base64UrlDecode(signatureEncoded);

            var keyBytes = Encoding.UTF8.GetBytes(_options.UnsubscribeSecretKey!);
            using var hmac = new HMACSHA256(keyBytes);
            var expectedSignature = hmac.ComputeHash(payloadBytes);

            if (!CryptographicOperations.FixedTimeEquals(expectedSignature, givenSignature))
                return null;

            var parts = Encoding.UTF8.GetString(payloadBytes).Split('|');
            if (parts.Length != 4) return null;

            return new UnsubscribeTokenClaims
            {
                ReceiverId       = parts[0],
                TenantId         = string.IsNullOrEmpty(parts[1]) ? null : parts[1],
                NotificationType = int.Parse(parts[2])
            };
        }
        catch
        {
            return null;
        }
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
               .TrimEnd('=')
               .Replace('+', '-')
               .Replace('/', '_');

    private static byte[] Base64UrlDecode(string s)
    {
        s = s.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "=";  break;
        }
        return Convert.FromBase64String(s);
    }
}
