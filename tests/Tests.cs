using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Ecoparcel.Sdk;
using Microsoft.Extensions.DependencyInjection;
using static Support;

/// <summary>Replay the shared fixtures through the public methods, offline. A plain program: no test framework.</summary>
internal static class Tests
{
    public static async Task<int> Main()
    {
        var tests = typeof(Tests).GetMethods(BindingFlags.NonPublic | BindingFlags.Static).Where(method => method.Name.StartsWith("Test")).ToList();
        var failed = 0;
        foreach (var test in tests)
        {
            try
            {
                await (Task)test.Invoke(null, null)!;
                Console.WriteLine($"ok      {test.Name}");
            }
            catch (Exception error)
            {
                failed++;
                Console.WriteLine($"FAILED  {test.Name}\n  {error}");
            }
        }
        Console.WriteLine($".NET {Environment.Version}: {tests.Count} tests, {failed} failed, {Directory.GetFiles($"{Contract}cases").Length} shared cases");
        return failed == 0 ? 0 : 1;
    }

    private static async Task TestSharedCases()
    {
        var covered = new HashSet<string>();
        foreach (var name in Directory.GetFiles($"{Contract}cases").Select(Path.GetFileName).Order())
        {
            var fixture = ReadContract($"cases/{name}");
            covered.Add((string)fixture["operationId"]!);
            var last = fixture["responses"]!.AsArray()[^1]!;
            var network = new FakeNetwork(fixture["responses"]!.AsArray().Select(response => Reply(response!)).ToArray());
            var call = () => CallCaseAsync(MakeClient(network), fixture);
            if (fixture["error"] is { } family) CheckError(await CheckThrowsAsync(ExceptionType((string)family!), call, name!), last, name!);
            else CheckResult(await call(), last, name!);
            Check(network.Sent.Count, (int)fixture["attempts"]!, $"{name} attempts");
            foreach (var sent in network.Sent) CheckRequest(sent, fixture["request"]!, name!);
        }
        Check(string.Join(",", ReadContract("operations.json").AsObject().Select(operation => operation.Key).Except(covered)), "", "operations without a case");
    }

    private static Type ExceptionType(string family) => typeof(ApiException).Assembly.GetType($"Ecoparcel.Sdk.{family.Replace("Error", "Exception")}", throwOnError: true)!;

    private static void CheckResult(object? result, JsonNode response, string name)
    {
        if (response["file"] is { } file) Check(Convert.ToBase64String((byte[])result!), (string)file!, name);
        else Check(result is null ? "null" : Canonical(result), Canonical(WithAbsent(response["body"], response)), name);
    }

    private static void CheckError(Exception exception, JsonNode response, string name)
    {
        var error = (ApiException)exception;
        var fields = new { code = error.Code, message = error.Message, field = error.Field, errors = error.Errors, request_id = error.RequestId, details = error.Details };
        Check(Canonical(fields), Canonical(response["body"]!["error"]), name);
        Check(error.Status, (int)response["status"]!, $"{name} status");
        Check(error.ToString().Contains(Key), false, $"{name}: the key stays out of the exception");
    }

    private static void CheckRequest(Sent sent, JsonNode expected, string name)
    {
        var parts = sent.Address.Split('?');
        var pairs = parts.Length == 1 ? [] : parts[1].Split('&').Select(pair => string.Join("=", pair.Split('=').Select(Uri.UnescapeDataString)));
        var wanted = expected["query"]!.AsArray().Select(pair => $"{pair![0]}={pair[1]}");
        Check($"{sent.Method} {parts[0]}", $"{expected["method"]} {EcoparcelClient.DefaultBaseUrl}{expected["path"]}", $"{name} request");
        Check(string.Join("&", pairs.Order()), string.Join("&", wanted.Order()), $"{name} query");
        Check((sent.Authorization, sent.Key), ($"Bearer {Key}", (string?)expected["idempotencyKey"]), $"{name} headers");
        Check(sent.Body.Length == 0 ? "null" : Canonical(JsonNode.Parse(sent.Body)), Canonical(expected["body"]), $"{name} body");
    }

    private static async Task TestEveryErrorCodeThrowsItsFamily()
    {
        foreach (var (code, error) in ReadContract("errors.json").AsObject())
        {
            var client = MakeClient(new(Reply((int)error!["status"]!, $$$"""{"error":{"code":"{{{code}}}"}}""")), retries: 0);
            await CheckThrowsAsync(ExceptionType((string)error["family"]!), () => client.GetBalanceAsync(), code);
        }
    }

    private static async Task TestAWriteWithoutAGivenKeyGetsOneAndKeepsIt()
    {
        var network = new FakeNetwork(Enumerable.Repeat<Func<HttpResponseMessage>>(() => throw new HttpRequestException("no answer"), 3).ToArray());
        var error = await CheckThrowsAsync<TransportException>(() => MakeClient(network).PayOrderAsync("K7M2QX"), "no answer");
        Check(network.Sent.Count, 3, "attempts");
        Check(network.Sent.All(sent => sent.Key == error.IdempotencyKey) && Guid.TryParse(error.IdempotencyKey, out _), true, "one key");
    }

    private static async Task TestAWriteWithoutAKeyIsNotRepeated()
    {
        var network = new FakeNetwork(() => throw new HttpRequestException("no answer"));
        var webhook = new WebhookCreate { Url = "https://shop.example.com/hook", Events = [WebhookEventType.LabelReady] };
        await CheckThrowsAsync<TransportException>(() => MakeClient(network).CreateWebhookAsync(webhook), "no answer");
        Check(network.Sent.Count, 1, "one attempt");
    }

    private static async Task TestOnlyTheFieldsYouSetAreSent()
    {
        var network = new FakeNetwork(Success("update_order"), Success("pay_order"));
        var client = MakeClient(network);
        await client.UpdateOrderAsync("K7M2QX", new() { AddOns = [], Variant = null });
        await client.PayOrderAsync("K7M2QX");
        Check(string.Join(" ", network.Sent.Select(sent => Encoding.UTF8.GetString(sent.Body))), """{"add_ons":[]} {}""", "bodies");
    }

    private static async Task TestWaitsAsLongAsTheApiAsksButNeverLongerThanTheTimeout()
    {
        var limited = ("RateLimit-Reset", "7");
        foreach (var (status, header, expected) in new[] { (429, limited, 7), (503, ("Retry-After", "4"), 4), (502, limited, 0) })
        {
            var waits = new List<TimeSpan>();
            await MakeClient(new(Reply(status, "", header), Reply(200, """{"items":[]}""")), waits).ListWebhooksAsync();
            Check(expected == 0 ? waits.Single() < TimeSpan.FromSeconds(1) : waits.Single() == TimeSpan.FromSeconds(expected), true, $"wait after {status}: {waits[0]}");
        }
        var client = MakeClient(new(Reply(429, "", limited)), timeout: TimeSpan.FromSeconds(5));
        var error = await CheckThrowsAsync<RateLimitException>(() => client.ListWebhooksAsync(), "long wait");
        Check(error.RetryAfter, TimeSpan.FromSeconds(7), "RetryAfter");
    }

    private static async Task TestAnswersThatAreNotTheContract()
    {
        foreach (var (status, body, type) in new[]
        {
            (200, "<html>", typeof(InvalidResponseException)),
            (200, """{"items":5}""", typeof(InvalidResponseException)),
            (200, "{}", typeof(InvalidResponseException)),
            (302, "", typeof(ApiException)),
            (403, "<html>blocked</html>", typeof(PermissionDeniedException)),
            (403, """{"error":{"code":1010}}""", typeof(PermissionDeniedException)),
        })
        {
            var error = await CheckThrowsAsync(type, () => MakeClient(new(Reply(status, body))).ListWebhooksAsync(), $"{status} {body}");
            Check((error as ApiException)?.Code ?? "unexpected_response", "unexpected_response", "code");
        }
        var webhooks = await MakeClient(new(Reply(200, """{"items":[],"later":1}"""))).ListWebhooksAsync();
        Check(webhooks.Items.Count, 0, "unknown fields are ignored");
    }

    private static async Task TestRequestReachesAnyApiPathAndNoOther()
    {
        var network = new FakeNetwork(Reply(503), Reply(200, "[1]"), Reply(204), Reply(503));
        var client = MakeClient(network);
        var answer = await client.RequestAsync(HttpMethod.Get, "/api/v2/later", new() { ["a"] = "b c", ["open"] = true, ["skip"] = null });
        Check((answer.ToString(), network.Sent[1].Line), ("[1]", "GET /api/v2/later?a=b%20c&open=true"), "list");
        Check(await client.RequestAsync(HttpMethod.Post, "/api/v2/later", body: new { x = 1, y = (string?)null }, idempotencyKey: "mine"), null, "empty answer");
        Check((network.Sent[2].Key, Encoding.UTF8.GetString(network.Sent[2].Body)), ("mine", """{"x":1}"""), "body");
        await CheckThrowsAsync<ServerException>(() => client.RequestAsync(HttpMethod.Post, "/api/v2/later"), "write without a key");
        foreach (var path in new[] { "https://other.example.com/api/x", "//other.example.com/api/x", "/other", "/api/../admin", "/api/%2e%2E/admin", "/api/x?a=1", "/api/x\n" })
            await CheckThrowsAsync<ArgumentException>(() => client.RequestAsync(HttpMethod.Get, path), path);
        await CheckThrowsAsync<ArgumentException>(() => client.RequestAsync(HttpMethod.Trace, "/api/v2/later"), "method");
        foreach (var id in new[] { "", ".", ".." }) await CheckThrowsAsync<ArgumentException>(() => client.GetOrderAsync(id), $"id '{id}'");
        await CheckThrowsAsync<ArgumentException>(() => client.PayOrderAsync("K7M2QX", idempotencyKey: ""), "empty key");
        Check(network.Sent.Count, 4, "requests");
    }

    private static async Task TestConfiguration()
    {
        foreach (var create in new Func<EcoparcelClient>[]
        {
            () => new(""), () => new("a b"), () => new("a\n"), () => new(baseUrl: "http://www.ecoparcel.eu"), () => new(baseUrl: "https://user@example.com"),
            () => new(baseUrl: "https://example.com/api"), () => new(baseUrl: "www.ecoparcel.eu"), () => new(timeout: TimeSpan.Zero),
            () => new(timeout: Timeout.InfiniteTimeSpan), () => new(retries: 9),
        }) await CheckThrowsAsync<ArgumentException>(() => Task.FromResult(create()), "configuration");
        var network = new FakeNetwork(Reply(200, """{"items":[]}"""));
        await new EcoparcelClient(baseUrl: "http://localhost:8000", httpClient: new(network)).ListWebhooksAsync();
        Check((network.Sent[0].Address, network.Sent[0].Authorization), ("http://localhost:8000/api/v2/webhooks", null), "visitor");
    }

    private static async Task TestDependencyInjection()
    {
        var network = new FakeNetwork(Reply(200, """{"items":[]}"""));
        var services = new ServiceCollection();
        services.AddEcoparcel(Key).ConfigurePrimaryHttpMessageHandler(() => network);
        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<EcoparcelClient>().ListWebhooksAsync();
        Check((network.Sent[0].Line, network.Sent[0].Authorization), ("GET /api/v2/webhooks", $"Bearer {Key}"), "request");
    }

    private static async Task TestPaginationReadsEveryPage()
    {
        var row = ReadContract("cases/list_orders.json")["responses"]![0]!["body"]!["items"]![0]!;
        var pages = new[] { 100, 30 }.Select(size => Reply(200, $$"""{"items":[{{string.Join(",", Enumerable.Repeat(row.ToJsonString(), size))}}],"count":130}"""));
        var network = new FakeNetwork(pages.ToArray());
        var client = MakeClient(network);
        var ids = new List<string>();
        await foreach (var order in Pagination.AllAsync((limit, offset, token) => client.ListOrdersAsync(limit: limit, offset: offset, cancellationToken: token)))
            ids.Add(order.Id);
        Check((ids.Count, ids[0]), (130, (string)row["id"]!), "rows");
        Check(string.Join(" ", network.Sent.Select(sent => sent.Address.Split('?')[1])), "limit=100&offset=0 limit=100&offset=100", "pages");
    }

    private static async Task TestWebhookVectors()
    {
        var shared = ReadContract("webhooks.json");
        var now = DateTimeOffset.FromUnixTimeSeconds((long)shared["now"]!);
        foreach (var vector in shared["vectors"]!.AsArray())
        {
            var (name, body) = ((string)vector!["name"]!, (string)vector["body"]!);
            var headers = vector["headers"].Deserialize<Dictionary<string, string>>()!;
            var wanted = JsonNode.Parse(body)!;
            WithAbsent(wanted["data"], vector);
            var verify = () => Webhook.Verify(Encoding.UTF8.GetBytes(body), headers, (string)shared["secret"]!, now: now);
            if ((bool)vector["valid"]!) Check(verify() is UnknownWebhookEvent unknown ? Canonical((object)unknown.Body) : Canonical((object)verify()), Canonical(wanted), name);
            else await CheckThrowsAsync<WebhookVerificationException>(() => Task.FromResult(verify()), name);
        }
        foreach (var secret in new[] { "", "whsec_", "whsec_***" })
            await CheckThrowsAsync<ArgumentException>(() => Task.FromResult(Webhook.Verify([], new Dictionary<string, string>(), secret)), $"secret '{secret}'");
    }

    /// <summary>A delivery signed at this moment.</summary>
    private static (byte[] Body, Dictionary<string, string> Headers, string Secret) SignNow(string body)
    {
        var (key, now) = (RandomNumberGenerator.GetBytes(24), DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        var signature = Convert.ToBase64String(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes($"evt_1.{now}.{body}")));
        var headers = new Dictionary<string, string> { ["Webhook-Id"] = "evt_1", ["Webhook-Timestamp"] = $"{now}", ["Webhook-Signature"] = $"v1,{signature}" };
        return (Encoding.UTF8.GetBytes(body), headers, $"whsec_{Convert.ToBase64String(key)}");
    }

    /// <summary>The handler is ours to configure, so real exchanges over loopback: a redirect, a slow answer, a cancelled call and nobody there.</summary>
    private static async Task TestRealTransport()
    {
        using var listener = new HttpListener { Prefixes = { "http://127.0.0.1:8001/" } };
        listener.Start();
        using var client = new EcoparcelClient(Key, "http://127.0.0.1:8001", TimeSpan.FromSeconds(1), retries: 0);
        var redirected = client.ListWebhooksAsync();
        var context = await listener.GetContextAsync();
        Check(context.Request.UserAgent, $"ecoparcel-dotnet/{Facts.SdkVersion}", "User-Agent");
        context.Response.Redirect("http://127.0.0.1:1/");
        context.Response.Close();
        Check((await CheckThrowsAsync<ApiException>(() => redirected, "redirect not followed")).Status, 302, "redirect");
        await CheckThrowsAsync<RequestTimeoutException>(() => client.ListWebhooksAsync(), "slow answer");
        using var cancellation = new CancellationTokenSource(100);
        await CheckThrowsAsync<TaskCanceledException>(() => client.ListWebhooksAsync(cancellation.Token), "cancelled by the caller");
        listener.Stop();
        await CheckThrowsAsync<TransportException>(() => client.ListWebhooksAsync(), "nobody listens");
    }

    /// <summary>Run the file as a user does and return what it prints and the files it saves. Only the network is replaced.</summary>
    private static async Task<string> RunRecipeAsync(Func<Task> main, FakeNetwork network)
    {
        var (console, handler, folder) = (Console.Out, Connection.CreateHandler, Environment.CurrentDirectory);
        var printed = new StringWriter { NewLine = "\n" };
        Environment.SetEnvironmentVariable("ECOPARCEL_API_KEY", Key);
        Environment.CurrentDirectory = Directory.CreateTempSubdirectory().FullName;
        Connection.CreateHandler = () => network;
        Console.SetOut(printed);
        try
        {
            await main();
            foreach (var file in Directory.GetFiles(".")) printed.WriteLine($"{Path.GetFileName(file)} {Convert.ToBase64String(File.ReadAllBytes(file))}");
            return printed.ToString();
        }
        finally
        {
            Console.SetOut(console);
            (Connection.CreateHandler, Environment.CurrentDirectory) = (handler, folder);
        }
    }

    private static async Task TestRecipes()
    {
        const string order = "POST /api/v2/orders", arrived = "K7M2QX01 in_transit: Parcel arrived at the sorting centre\n";
        (string, bool, string)[] ordered = [(order, true, "\"reference\":\"1042\",\"expected_total\":\"12.40\",\"pay\":true")];
        var problems = new JsonArray(new JsonObject { ["field"] = "parcels.0.value", ["message"] = "Missing." }, new JsonObject { ["field"] = "consignee.city", ["message"] = "Missing." });
        foreach (var (name, main, replies, requests, expected) in new (string, Func<Task>, Func<HttpResponseMessage>[], (string Line, bool HasKey, string Fields)[], string)[]
        {
            ("quickstart", Quickstart.Main, [Success("create_order")], [(order, true, "\"reference\":\"1042\",\"pay\":true")],
                "K7M2QX new 12.40 https://www.ecoparcel.eu/tracking/K7M2QX/\nK7M2QX.pdf JVBERi0xLjcK\n"),
            ("quote", QuoteShipment.Main, [Success("get_quote")], [("POST /api/v2/quotes", false, "\"consignee\":{\"country\":\"DE\",\"postcode\":\"10115\"}")],
                "door_to_door economy: 12.40 EUR, 2-4 working days\nlocker_to_locker: A parcel is heavier than we take.\n"),
            ("parcel_locker", ParcelLocker.Main, [Success("create_order.draft"), Success("list_service_points"), Success("pay_order.locker")],
                [(order, true, "\"transportation_type\":\"locker_to_locker\""), ("GET /api/v2/service-points?order=K7M2QX", false, ""),
                    ("POST /api/v2/orders/K7M2QX/pay", true, "\"shipper_point\":\"90211\",\"consignee_point\":\"184223\",\"expected_total\":\"12.40\"")],
                "K7M2QX new: to Locker Invalidenstr., Invalidenstr. 50, Berlin\n"),
            ("track, own", () => Track.Main(["K7M2QX"]), [Success("get_tracking")], [("GET /api/v2/tracking/K7M2QX", false, "")], arrived),
            ("track, other", () => Track.Main(["K7M2QX", "10115"]), [Success("get_tracking")], [("GET /api/v2/tracking/K7M2QX?postcode=10115", false, "")], arrived),
            ("errors, fields", Errors.Main, [Refused("validation_error", errors: problems)], ordered, "parcels.0.value: Missing.\nconsignee.city: Missing.\n"),
            ("errors, price", Errors.Main, [Refused("price_changed", new() { ["total"] = "13.10" })], ordered,
                "Nothing was charged. The price is now 13.10 EUR: ask before you pay it.\n"),
            ("errors, rate", Errors.Main, [Refused("rate_limited", headers: ("Retry-After", "120"))], ordered, "Too many requests. Run this again in 120 seconds.\n"),
        })
        {
            var network = new FakeNetwork(replies);
            Check(await RunRecipeAsync(main, network), expected, $"{name} prints");
            Check(string.Join("\n", network.Sent.Select(sent => sent.Line)), string.Join("\n", requests.Select(request => request.Line)), $"{name} calls");
            foreach (var (sent, request) in network.Sent.Zip(requests)) CheckRecipeRequest(sent, request.HasKey, request.Fields, name);
        }

        static void CheckRecipeRequest(Sent sent, bool hasKey, string fields, string name)
        {
            Check(sent.Key is not null, hasKey, $"{name} key of {sent.Line}");
            var body = sent.Body.Length == 0 ? [] : JsonNode.Parse(sent.Body)!.AsObject();
            foreach (var (field, value) in JsonNode.Parse($"{{{fields}}}")!.AsObject()) Check(Canonical(body[field]), Canonical(value), $"{name} {field}");
        }
    }

    /// <summary>A real exchange over loopback: a genuine event is handled once, a forged one is refused.</summary>
    private static async Task TestWebhookRecipe()
    {
        var vector = ReadContract("webhooks.json")["vectors"]!.AsArray().Single(item => (string)item!["name"]! == "label.ready")!;
        var (body, headers, secret) = SignNow((string)vector["body"]!);
        Environment.SetEnvironmentVariable("ECOPARCEL_WEBHOOK_SECRET", secret);
        var statuses = new List<int>();
        using var http = new HttpClient();
        var printed = await RunRecipeAsync(async () =>
        {
            _ = Webhooks.Main();
            foreach (var signature in new[] { headers["Webhook-Signature"], headers["Webhook-Signature"], "v1,AAAA" })
            {
                headers["Webhook-Signature"] = signature;
                using var request = new HttpRequestMessage(HttpMethod.Post, "http://127.0.0.1:8000/") { Content = new ByteArrayContent(body) };
                foreach (var (name, value) in headers) request.Headers.Add(name, value);
                using var response = await http.SendAsync(request);
                statuses.Add((int)response.StatusCode);
            }
        }, new FakeNetwork());
        Check((string.Join(" ", statuses), printed), ("200 200 400", "K7M2QX: the label can be downloaded\n"), "statuses and handled events");
    }
}
