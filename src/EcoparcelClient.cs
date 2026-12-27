using System.Text.Json;
using System.Text.RegularExpressions;

namespace Ecoparcel.Sdk;

/// <summary>Every operation of the Ecoparcel API. Without a key only the public operations answer. Create one client and share it.</summary>
/// <remarks>Reads, and writes with an Idempotency-Key, are sent again after a 429, a 5xx or a network failure.</remarks>
public sealed class EcoparcelClient : Operations, IDisposable
{
    /// <summary>The address of the API.</summary>
    public const string DefaultBaseUrl = "https://www.ecoparcel.eu";

    private static readonly HashSet<HttpMethod> Methods = [HttpMethod.Get, HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete];

    /// <summary>Create a client.</summary>
    /// <param name="apiKey">Your key. Keep it on the server.</param>
    /// <param name="baseUrl">Another address of the API: https, or http on this machine.</param>
    /// <param name="timeout">The limit of one attempt and the longest wait before a retry, 90 seconds by default. Keep it above 60: CreateOrderAsync and PayOrderAsync wait that long for the label.</param>
    /// <param name="retries">How often a call that is safe to repeat is sent again, zero to five.</param>
    /// <param name="httpClient">Your own HttpClient. It keeps its own Timeout as well, and you dispose of it. Give it a handler that follows no redirects.</param>
    public EcoparcelClient(string? apiKey = null, string baseUrl = DefaultBaseUrl, TimeSpan? timeout = null, int retries = 2, HttpClient? httpClient = null)
        : this(new Connection(apiKey, baseUrl, timeout ?? TimeSpan.FromSeconds(90), retries, httpClient)) { }

    private EcoparcelClient(Connection connection) : base(connection) { }

    /// <summary>Call any API path and return its JSON, or null for an empty answer. SDK versioning does not cover these answers.</summary>
    /// <remarks>No Idempotency-Key is added here. Pass one only where the operation documents it: it also allows retries of the write.</remarks>
    /// <param name="method">GET, POST, PUT, PATCH or DELETE.</param>
    /// <param name="path">A percent-encoded path under /api/.</param>
    /// <param name="query">Filters. One that is null is not sent, a list repeats its name.</param>
    /// <param name="body">Any object, sent as JSON. A property that is null is left out.</param>
    /// <param name="idempotencyKey">Your own key for this write.</param>
    /// <param name="timeout">Replaces the timeout of the client for this call.</param>
    /// <param name="retries">Replaces the retries of the client for this call.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public async Task<JsonElement?> RequestAsync(HttpMethod method, string path, Dictionary<string, object?>? query = null, object? body = null,
        string? idempotencyKey = null, TimeSpan? timeout = null, int? retries = null, CancellationToken cancellationToken = default)
    {
        if (!Methods.Contains(method)) throw new ArgumentException("Expected GET, POST, PUT, PATCH or DELETE.", nameof(method));
        var response = await Connection.SendAsync(method, RequireApiPath(path), query, body, idempotencyKey: idempotencyKey, timeout: timeout,
            retries: retries, cancellationToken: cancellationToken).ConfigureAwait(false);
        return response.Body.Length == 0 ? null : response.Read<JsonElement>();
    }

    /// <summary>Release the pooled connections.</summary>
    public void Dispose() => Connection.Dispose();

    /// <summary>Keep the key on the API: no host, query, fragment or dot segment, also percent-encoded.</summary>
    private static string RequireApiPath(string path)
    {
        if (!Regex.IsMatch(path, @"\A/api/(?:[A-Za-z0-9._~!$&'()*+,;=:@/-]|%[0-9A-Fa-f]{2})*\z")
            || Regex.IsMatch(path, @"(?:/|%2f|%5c)(?:\.|%2e){1,2}(?:/|%2f|%5c|\z)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            throw new ArgumentException("Expected a percent-encoded path under /api/ without a query, fragment or dot segments.", nameof(path));
        return path;
    }
}
