using System.Collections;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ecoparcel.Sdk;

/// <summary>A complete answer.</summary>
internal sealed record Response(int Status, HttpResponseHeaders Headers, byte[] Body)
{
    internal bool IsSuccess => Status is >= 200 and < 300;

    /// <summary>How long the API asks to wait. RateLimit-Reset is on every answer and only counts on a 429.</summary>
    internal TimeSpan? ServerWait => HeaderWait("Retry-After") ?? (Status == 429 ? HeaderWait("RateLimit-Reset") : null);

    internal string? Header(string name) => Headers.TryGetValues(name, out var values) ? values.First() : null;

    /// <summary>The body as a typed value. Fields this version does not know are ignored; a missing required one is an InvalidResponseException.</summary>
    internal T Read<T>()
    {
        try
        {
            return JsonSerializer.Deserialize<T>(Body, Wire.Json) ?? throw new JsonException("The body is null.");
        }
        catch (JsonException error)
        {
            throw new InvalidResponseException($"HTTP {Status} with a body that does not match {typeof(T).Name}.", error);
        }
    }

    private TimeSpan? HeaderWait(string name)
    {
        if (!RetryConditionHeaderValue.TryParse(Header(name), out var value)) return null;
        var wait = value.Delta ?? value.Date - DateTimeOffset.UtcNow;
        return wait < TimeSpan.Zero ? TimeSpan.Zero : wait;
    }
}

/// <summary>How values are written for the API.</summary>
internal static class Wire
{
    internal static readonly JsonSerializerOptions Json = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    internal static byte[] Serialize(object body) => JsonSerializer.SerializeToUtf8Bytes(body, body.GetType(), Json);

    internal static HttpContent? JsonContent(byte[]? json) =>
        json is null ? null : new ByteArrayContent(json) { Headers = { ContentType = new("application/json") } };

    /// <summary>The query string: null is left out, a list repeats its name.</summary>
    internal static string Query(Dictionary<string, object?>? query)
    {
        var pairs = from field in query ?? []
                    from item in field.Value is IEnumerable list and not string ? list.Cast<object?>() : [field.Value]
                    where item is not null
                    select $"{Uri.EscapeDataString(field.Key)}={Uri.EscapeDataString(Text(item))}";
        var joined = string.Join('&', pairs);
        return joined == "" ? "" : $"?{joined}";
    }

    private static string Text(object value) => value is bool flag ? (flag ? "true" : "false") : Convert.ToString(value, CultureInfo.InvariantCulture)!;
}
