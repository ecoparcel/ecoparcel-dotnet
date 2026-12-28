using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Ecoparcel.Sdk;

/// <summary>One request as it went out.</summary>
internal sealed record Sent(string Method, string Address, string? Key, string? Authorization, string? ContentType, byte[] Body)
{
    internal string Line => $"{Method} {Address.Replace(EcoparcelClient.DefaultBaseUrl, "")}";
}

/// <summary>Takes the place of the network: records requests and gives these answers in turn.</summary>
internal sealed class FakeNetwork(params Func<HttpResponseMessage>[] replies) : HttpMessageHandler
{
    internal List<Sent> Sent { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = request.Content is null ? [] : await request.Content.ReadAsByteArrayAsync(cancellationToken);
        var key = request.Headers.TryGetValues("Idempotency-Key", out var keys) ? keys.Single() : null;
        Sent.Add(new(request.Method.Method, request.RequestUri!.AbsoluteUri, key, request.Headers.Authorization?.ToString(), request.Content?.Headers.ContentType?.ToString(), body));
        return Sent.Count <= replies.Length ? replies[Sent.Count - 1]() : throw new InvalidOperationException($"Unexpected request {Sent[^1].Line}");
    }
}

/// <summary>Fixtures, answers and comparisons.</summary>
internal static class Support
{
    internal const string Key = "ecp_test_fixture";
    internal static readonly string Contract = Path.Combine(SourceFolder(), "../contract/");

    private static string SourceFolder([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;

    internal static JsonNode ReadContract(string name) => JsonNode.Parse(File.ReadAllText(Contract + name))!;

    internal static Func<HttpResponseMessage> Reply(int status, string body = "", params (string Name, string Value)[] headers) =>
        Reply(status, Encoding.UTF8.GetBytes(body), headers);

    private static Func<HttpResponseMessage> Reply(int status, byte[] body, (string Name, string Value)[] headers) => () =>
    {
        var response = new HttpResponseMessage((HttpStatusCode)status) { Content = new ByteArrayContent(body) };
        foreach (var (name, value) in headers) response.Headers.TryAddWithoutValidation(name, value);
        return response;
    };

    /// <summary>A fixture's answer as HTTP.</summary>
    internal static Func<HttpResponseMessage> Reply(JsonNode response)
    {
        var body = response["file"] is { } file ? Convert.FromBase64String((string)file!) : Encoding.UTF8.GetBytes(response["body"]?.ToJsonString() ?? "");
        return Reply((int)response["status"]!, body, response["headers"]!.AsObject().Select(header => (header.Key, (string)header.Value!)).ToArray());
    }

    /// <summary>The first answer of a fixture.</summary>
    internal static Func<HttpResponseMessage> Success(string name) => Reply(ReadContract($"cases/{name}.json")["responses"]![0]!);

    /// <summary>The error envelope of one code.</summary>
    internal static Func<HttpResponseMessage> Refused(string code, JsonObject? details = null, JsonArray? errors = null, params (string Name, string Value)[] headers)
    {
        var error = ReadContract("errors.json")[code]!;
        var body = new JsonObject { ["error"] = new JsonObject { ["code"] = code, ["message"] = (string)error["message"]!, ["errors"] = errors ?? [], ["details"] = details ?? [] } };
        return Reply((int)error["status"]!, body.ToJsonString(), headers);
    }

    /// <summary>A client on the fake network that records its waits instead of waiting.</summary>
    internal static EcoparcelClient MakeClient(FakeNetwork network, List<TimeSpan>? waits = null, TimeSpan? timeout = null, int retries = 2)
    {
        var client = new EcoparcelClient(Key, timeout: timeout, retries: retries, httpClient: new HttpClient(network));
        client.Connection.Delay = (wait, _) =>
        {
            waits?.Add(wait);
            return Task.CompletedTask;
        };
        return client;
    }

    internal static string Pascal(string name) => string.Concat(name.Split('_').Select(word => char.ToUpperInvariant(word[0]) + word[1..]));

    /// <summary>JSON with keys in one order and one number type, so two documents compare by content.</summary>
    internal static string Canonical(JsonNode? value) => value switch
    {
        JsonObject fields => "{" + string.Join(",", fields.OrderBy(field => field.Key, StringComparer.Ordinal).Select(field => $"{field.Key}:{Canonical(field.Value)}")) + "}",
        JsonArray items => "[" + string.Join(",", items.Select(Canonical)) + "]",
        JsonValue number when number.GetValueKind() == JsonValueKind.Number => JsonSerializer.Serialize(number.Deserialize<double>()),
        _ => value?.ToJsonString() ?? "null",
    };

    /// <summary>What a typed answer must hold: the body, and what the fields it leaves out read as.</summary>
    internal static JsonNode? WithAbsent(JsonNode? body, JsonNode fixture)
    {
        foreach (var (name, value) in fixture["absent"]?.AsObject() ?? []) body![name] = value?.DeepClone();
        return body;
    }

    internal static string Canonical(object value) => Canonical(JsonSerializer.SerializeToNode(value, value.GetType()));

    /// <summary>Call the method a fixture is about, the way a user would.</summary>
    internal static async Task<object?> CallCaseAsync(EcoparcelClient client, JsonNode fixture)
    {
        var name = $"{Pascal((string)fixture["operationId"]!)}Async";
        var method = typeof(EcoparcelClient).GetMethods().Where(item => item.Name == name).MaxBy(item => item.GetParameters().Length)!;
        var values = new Dictionary<string, JsonNode?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (parameter, value) in method.GetParameters().Zip(fixture["arguments"]!.AsArray())) values[parameter.Name!] = value;
        foreach (var (option, value) in fixture["options"]!.AsObject()) values[Pascal(option)] = value;
        var request = fixture["request"]!;
        foreach (var part in new[] { "body", "idempotencyKey" }.Where(part => request[part] is not null)) values[part] = request[part];
        var arguments = method.GetParameters().Select(item => values.Remove(item.Name!, out var value) ? value.Deserialize(item.ParameterType) : Default(item)).ToArray();
        Check(string.Join(",", values.Keys), "", "arguments the method does not take");
        var task = (Task)method.Invoke(client, arguments)!;
        await task;
        return method.ReturnType == typeof(Task) ? null : task.GetType().GetProperty("Result")!.GetValue(task);
    }

    private static object? Default(ParameterInfo parameter) => parameter.ParameterType == typeof(CancellationToken) ? CancellationToken.None : parameter.DefaultValue;

    internal static void Check<T>(T actual, T expected, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new InvalidOperationException($"{what}\n  expected {expected}\n  got      {actual}");
    }

    /// <summary>The exception must have exactly this class.</summary>
    internal static async Task<Exception> CheckThrowsAsync(Type type, Func<Task> run, string what)
    {
        try
        {
            await run();
        }
        catch (Exception error)
        {
            Check(error.GetType(), type, $"{what}: {error.Message}");
            return error;
        }
        throw new InvalidOperationException($"{what}: expected {type.Name}");
    }

    internal static async Task<T> CheckThrowsAsync<T>(Func<Task> run, string what) where T : Exception => (T)await CheckThrowsAsync(typeof(T), run, what);
}
