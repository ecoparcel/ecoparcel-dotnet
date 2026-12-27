using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Ecoparcel.Sdk;

/// <summary>An event of a webhook, such as <see cref="LabelReadyEvent"/>. One this version does not know is an <see cref="UnknownWebhookEvent"/>.</summary>
public interface IWebhookEvent
{
    /// <summary>Event type.</summary>
    string Type { get; }
}

/// <summary>An event type this version does not know.</summary>
public sealed class UnknownWebhookEvent(string type, JsonElement body) : IWebhookEvent
{
    /// <summary>Event type.</summary>
    public string Type { get; } = type;

    /// <summary>The whole event as it arrived.</summary>
    public JsonElement Body { get; } = body;
}

/// <remarks>Verify checks that a delivery really comes from Ecoparcel (Standard Webhooks, HMAC-SHA256).</remarks>
public sealed partial class Webhook
{
    /// <summary>Return the event of a genuine delivery, or throw <see cref="WebhookVerificationException"/>.</summary>
    /// <param name="body">The raw request body, not a parsed one.</param>
    /// <param name="headers">The request headers. ASP.NET Core's Request.Headers fits as it is.</param>
    /// <param name="secret">The whsec_ secret of the endpoint.</param>
    /// <param name="tolerance">How old a delivery may be, five minutes by default.</param>
    /// <param name="now">The time to compare with, for tests.</param>
    public static IWebhookEvent Verify<TValue>(byte[] body, IEnumerable<KeyValuePair<string, TValue>> headers, string secret,
        TimeSpan? tolerance = null, DateTimeOffset? now = null)
    {
        var key = SigningKey(secret);
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, value) in headers) values[name] = value?.ToString() ?? "";
        var timestamp = values.GetValueOrDefault("webhook-timestamp", "");
        RequireRecent(timestamp, tolerance ?? TimeSpan.FromMinutes(5), now ?? DateTimeOffset.UtcNow);
        byte[] signed = [.. Encoding.UTF8.GetBytes($"{values.GetValueOrDefault("webhook-id")}.{timestamp}."), .. body];
        var expected = Encoding.UTF8.GetBytes($"v1,{Convert.ToBase64String(HMACSHA256.HashData(key, signed))}");
        var signatures = values.GetValueOrDefault("webhook-signature", "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (!signatures.Any(item => CryptographicOperations.FixedTimeEquals(expected, Encoding.UTF8.GetBytes(item))))
            throw new WebhookVerificationException("No webhook signature matches.");
        return ReadEvent(body);
    }

    /// <summary>The bytes behind a whsec_ secret. An empty key would accept anyone's signature.</summary>
    private static byte[] SigningKey(string secret)
    {
        var text = secret.StartsWith("whsec_", StringComparison.Ordinal) ? secret[6..] : secret;
        var key = new byte[text.Length];
        if (!Convert.TryFromBase64String(text, key, out var length) || length < 16)
            throw new ArgumentException("Expected the whsec_ secret of the webhook endpoint.", nameof(secret));
        return key[..length];
    }

    /// <summary>Refuse a delivery that was recorded and sent again later.</summary>
    private static void RequireRecent(string timestamp, TimeSpan tolerance, DateTimeOffset now)
    {
        if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            || Math.Abs(now.ToUnixTimeSeconds() - seconds) > tolerance.TotalSeconds)
            throw new WebhookVerificationException("The webhook timestamp is missing or outside the tolerance.");
    }

    private static IWebhookEvent ReadEvent(byte[] body)
    {
        try
        {
            var content = JsonSerializer.Deserialize<JsonElement>(body);
            var type = content.GetProperty("type").GetString() ?? "";
            return Facts.WebhookEvents.TryGetValue(type, out var model) ? (IWebhookEvent)content.Deserialize(model, Wire.Json)! : new UnknownWebhookEvent(type, content);
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new WebhookVerificationException("The webhook body is not an event.", error);
        }
    }
}
