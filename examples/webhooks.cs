using System.Net;
using Ecoparcel.Sdk;

/// <summary>Receive webhooks: check the signature, handle each event once, answer fast.</summary>
/// <remarks><c>ECOPARCEL_WEBHOOK_SECRET</c> is the secret <c>CreateWebhookAsync</c> returned.</remarks>
internal static class Webhooks
{
    /// <summary>Keep these in your database: the same event can arrive more than once, also after a restart.</summary>
    private static readonly HashSet<string> HandledIds = [];

    public static async Task Main()
    {
        using var listener = new HttpListener { Prefixes = { "http://127.0.0.1:8000/" } };
        listener.Start();
        while (true)
        {
            var context = await listener.GetContextAsync();
            context.Response.StatusCode = await ReceiveAsync(context.Request);
            context.Response.Close();
        }
    }

    /// <summary>Answer 400 to anything forged and 200 to the rest, within 10 seconds. The same steps fit any framework, as long as it gives you the raw body.</summary>
    private static async Task<int> ReceiveAsync(HttpListenerRequest request)
    {
        using var body = new MemoryStream();
        await request.InputStream.CopyToAsync(body);
        var headers = request.Headers.AllKeys.ToDictionary(name => name!, name => request.Headers[name]);
        try
        {
            var webhook = Webhook.Verify(body.ToArray(), headers, Environment.GetEnvironmentVariable("ECOPARCEL_WEBHOOK_SECRET")!);
            var webhookId = request.Headers["webhook-id"]!;
            if (!HandledIds.Contains(webhookId)) HandleEvent(webhook);
            HandledIds.Add(webhookId);
            return 200;
        }
        catch (WebhookVerificationException)
        {
            return 400;
        }
    }

    /// <summary>Act on the events you need and ignore the rest. An event type this SDK does not know is an UnknownWebhookEvent.</summary>
    private static void HandleEvent(IWebhookEvent webhook)
    {
        switch (webhook)
        {
            case LabelReadyEvent { Data: var order }:
                Console.WriteLine($"{order.Id}: the label can be downloaded");
                break;
            case TrackingUpdatedEvent { Data: var tracking }:
                Console.WriteLine($"{tracking.OrderId}: {tracking.Status}");
                break;
            case OrderDeliveredEvent { Data: var tracking }:
                Console.WriteLine($"{tracking.OrderId}: delivered");
                break;
        }
    }
}
