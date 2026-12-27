using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Ecoparcel.Sdk;

/// <summary>The one place that talks HTTP: auth, retries, idempotency keys and decoding.</summary>
internal sealed class Connection : IDisposable
{
    private static readonly HashSet<HttpMethod> IdempotentMethods = [HttpMethod.Get, HttpMethod.Put, HttpMethod.Delete];
    private static readonly HashSet<int> RetryStatuses = [429, 500, 502, 503, 504];
    private readonly AuthenticationHeaderValue? authorization;
    private readonly string origin;
    private readonly TimeSpan timeout;
    private readonly int retries;
    private readonly HttpClient http;
    private readonly bool ownsHttp;

    internal Connection(string? apiKey, string baseUrl, TimeSpan timeout, int retries, HttpClient? httpClient)
    {
        if (apiKey is not null && !Regex.IsMatch(apiKey, @"\A[\x21-\x7e]+\z")) throw new ArgumentException("Expected an API key without spaces.", nameof(apiKey));
        RequireLimits(timeout, retries);
        authorization = apiKey is null ? null : new AuthenticationHeaderValue("Bearer", apiKey);
        origin = RequireOrigin(baseUrl);
        (this.timeout, this.retries, ownsHttp) = (timeout, retries, httpClient is null);
        http = httpClient ?? new HttpClient(CreateHandler()) { Timeout = Timeout.InfiniteTimeSpan };
    }

    /// <summary>The network. The tests replace it to run the recipes as they are.</summary>
    internal static Func<HttpMessageHandler> CreateHandler { get; set; } = () => new SocketsHttpHandler
    {
        AllowAutoRedirect = false, UseCookies = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    };

    internal Func<TimeSpan, CancellationToken, Task> Delay { get; set; } = Task.Delay;

    /// <summary>A key no other write has.</summary>
    internal static string NewIdempotencyKey() => Guid.NewGuid().ToString();

    /// <summary>Fill the path. An empty or dot value would address another resource.</summary>
    internal static string Path(string template, params object[] values)
    {
        var position = 0;
        return Regex.Replace(template, @"\{\w+\}", _ =>
        {
            var value = Convert.ToString(values[position++], CultureInfo.InvariantCulture);
            if (value is null or "" or "." or "..") throw new ArgumentException("Expected a non-empty id.");
            return Uri.EscapeDataString(value);
        });
    }

    /// <summary>Send one operation and build its typed result.</summary>
    internal async Task<T> CallAsync<T>(HttpMethod method, string path, Dictionary<string, object?>? query = null, object? body = null,
        string? idempotencyKey = null, bool isReadOnly = false, CancellationToken cancellationToken = default)
    {
        var response = await SendAsync(method, path, query, body, idempotencyKey, isReadOnly, cancellationToken: cancellationToken).ConfigureAwait(false);
        return response.Read<T>();
    }

    /// <summary>Send one operation that answers with a file.</summary>
    internal async Task<byte[]> DownloadAsync(HttpMethod method, string path, Dictionary<string, object?>? query = null, CancellationToken cancellationToken = default)
    {
        var response = await SendAsync(method, path, query, cancellationToken: cancellationToken).ConfigureAwait(false);
        return response.Body;
    }

    /// <summary>Return the successful response or throw. Every attempt of a write carries the same key; isReadOnly marks a POST that is safe to repeat.</summary>
    internal async Task<Response> SendAsync(HttpMethod method, string path, Dictionary<string, object?>? query = null, object? body = null,
        string? idempotencyKey = null, bool isReadOnly = false, TimeSpan? timeout = null, int? retries = null,
        CancellationToken cancellationToken = default)
    {
        var (limit, repeats) = (timeout ?? this.timeout, retries ?? this.retries);
        RequireLimits(limit, repeats);
        if (idempotencyKey == "") throw new ArgumentException("Expected a non-empty idempotency key.", nameof(idempotencyKey));
        var address = origin + path + Wire.Query(query);
        var json = body is null ? null : Wire.Serialize(body);
        var canRepeat = IdempotentMethods.Contains(method) || isReadOnly || idempotencyKey is not null;
        try
        {
            return await AttemptAsync(() => CreateRequest(method, address, json, idempotencyKey), canRepeat ? repeats : 0, limit, cancellationToken).ConfigureAwait(false);
        }
        catch (EcoparcelException error)
        {
            error.IdempotencyKey = idempotencyKey;
            throw;
        }
    }

    public void Dispose()
    {
        if (ownsHttp) http.Dispose();
    }

    /// <summary>Send until a success, a refusal that a retry cannot change, or the last attempt.</summary>
    private async Task<Response> AttemptAsync(Func<HttpRequestMessage> createRequest, int repeats, TimeSpan limit, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            var wait = TimeSpan.FromSeconds((0.25 + Random.Shared.NextDouble() / 4) * Math.Pow(2, attempt));
            try
            {
                using var request = createRequest();
                var response = await ExchangeAsync(request, limit, cancellationToken).ConfigureAwait(false);
                if (response.IsSuccess) return response;
                if (response.ServerWait > wait) wait = response.ServerWait.Value;
                if (attempt == repeats || !RetryStatuses.Contains(response.Status) || wait > limit) throw ApiException.From(response);
            }
            catch (TransportException) when (attempt < repeats) { }
            await Delay(wait, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>One attempt, headers and body within the limit.</summary>
    private async Task<Response> ExchangeAsync(HttpRequestMessage request, TimeSpan limit, CancellationToken cancellationToken)
    {
        using var timer = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timer.CancelAfter(limit);
        try
        {
            using var response = await http.SendAsync(request, timer.Token).ConfigureAwait(false);
            return new Response((int)response.StatusCode, response.Headers, await response.Content.ReadAsByteArrayAsync(timer.Token).ConfigureAwait(false));
        }
        catch (HttpRequestException error)
        {
            throw new TransportException($"No answer from the API: {error.HttpRequestError}.", error);
        }
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested)
        {
            throw new RequestTimeoutException("No answer from the API within the timeout.", error);
        }
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string address, byte[]? json, string? idempotencyKey)
    {
        var request = new HttpRequestMessage(method, address) { Content = Wire.JsonContent(json) };
        // Without a content .NET repeats a write by itself when a pooled connection turns out to be closed.
        if (method != HttpMethod.Get) request.Content ??= new ByteArrayContent([]);
        request.Headers.Authorization = authorization;
        request.Headers.Accept.ParseAdd("application/json, */*;q=0.5");
        request.Headers.UserAgent.ParseAdd($"ecoparcel-dotnet/{Facts.SdkVersion}");
        if (idempotencyKey is not null) request.Headers.Add("Idempotency-Key", idempotencyKey);
        return request;
    }

    /// <summary>Refuse a timeout or a number of retries the client cannot keep.</summary>
    private static void RequireLimits(TimeSpan timeout, int retries)
    {
        if (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > int.MaxValue || retries is < 0 or > 5)
            throw new ArgumentException("Expected a positive timeout and zero to five retries.");
    }

    /// <summary>HTTPS only, except on this machine.</summary>
    private static string RequireOrigin(string baseUrl)
    {
        var isAddress = Uri.TryCreate(baseUrl, UriKind.Absolute, out var address);
        var isAllowed = isAddress && (address!.Scheme == Uri.UriSchemeHttps || address.Scheme == Uri.UriSchemeHttp && address.Host is "localhost" or "127.0.0.1");
        if (!isAllowed || address!.UserInfo != "" || address.PathAndQuery != "/" || address.Fragment != "")
            throw new ArgumentException("Expected an https:// address without credentials, path, query or fragment.", nameof(baseUrl));
        return address.GetLeftPart(UriPartial.Authority);
    }
}
