namespace Ecoparcel.Sdk;

/// <summary>Every operation of the API.</summary>
public abstract class Operations
{
    private protected Operations(Connection connection) => Connection = connection;

    internal Connection Connection { get; }

    /// <summary>Get the balance.</summary>
    /// <remarks>Your balance and what a payment can use now.</remarks>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Balance> GetBalanceAsync(CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Balance>(HttpMethod.Get, "/api/v2/balance", cancellationToken: cancellationToken);

    /// <summary>List orders.</summary>
    /// <remarks>Your orders, newest first, wherever they were made: the API, the website or a shop.</remarks>
    /// <param name="search">Text in the id, reference, names or cities.</param>
    /// <param name="status">Any of these; repeat the parameter. Known values: <c>draft</c>, <c>in_queue</c>, <c>new</c>, <c>in_transit</c>, <c>partially_completed</c>, <c>completed</c>, <c>rejected</c>, <c>cancelled</c>, <c>refunded</c>.</param>
    /// <param name="isPaid"><c>true</c> for paid orders only, <c>false</c> for unpaid ones only.</param>
    /// <param name="source">Only orders made here. Known values: <see cref="T:Ecoparcel.Sdk.OrderSource"/>.</param>
    /// <param name="createdFrom">Made on this day (UTC) or later.</param>
    /// <param name="createdTo">Made on this day (UTC) or earlier.</param>
    /// <param name="limit">Rows per page, at most 100.</param>
    /// <param name="offset">Rows to skip, at most 100000.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Page<OrderSummary>> ListOrdersAsync(string? search = null, IReadOnlyList<string>? status = null, bool? isPaid = null, string? source = null, string? createdFrom = null, string? createdTo = null, long? limit = null, long? offset = null, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Page<OrderSummary>>(HttpMethod.Get, "/api/v2/orders", query: new() { ["search"] = search, ["status"] = status, ["is_paid"] = isPaid, ["source"] = source, ["created_from"] = createdFrom, ["created_to"] = createdTo, ["limit"] = limit, ["offset"] = offset }, cancellationToken: cancellationToken);

    /// <summary>Create an order.</summary>
    /// <remarks>
    /// <para>Send who sends, who receives and one entry for every parcel. With <c>pay: true</c> the answer is the paid order with its <c>label</c>.</para>
    /// <para>Without <c>pay</c> the order is saved unpaid, with the status <c>draft</c>, and nothing is charged. Its answer has no <c>label</c> and no <c>tracking_url</c>. An order nobody pays is deleted after 14 days.</para>
    /// <para>Left out: <c>shipper</c> comes from your default sender in My Addresses, and <c>parcels</c>, or part of a parcel, from your default package in My Packages. Without that default the order is refused, nothing is saved or charged, and the error names every missing field.</para>
    /// <para>No double orders: the same <c>reference</c> again returns the first order and charges nothing, while that order is unpaid or waits for the courier. Its label comes along when it is ready. With another recipient, address, parcel or service the same <c>reference</c> is a 409. Once the first order is on its way, cancelled or refunded, the <c>reference</c> can start a new order. Without a <c>reference</c> every call is a new order.</para>
    /// <para>Lockers: send a <c>transportation_type</c> with a locker and the nearest points are taken. To let your customer pick, save the order without <c>pay</c>, show the points of <c>GET /service-points</c> and pay with the chosen ones. With no point nearby the order is saved without one, and it cannot be paid until it has a point or a door service.</para>
    /// <para>Balance and card are not enough: a 402. Nothing is saved or charged.</para>
    /// <para>202: the payment is not confirmed yet and the order is kept. Do not pay again, read the order.</para>
    /// <para>The answer is short. Everything else about the order is in <c>GET /orders/{order}</c>.</para>
    /// </remarks>
    /// <param name="body">The request.</param>
    /// <param name="idempotencyKey">Your own key, to repeat this call safely after a restart. Without one the SDK makes it.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<OrderReceipt> CreateOrderAsync(OrderCreate body, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<OrderReceipt>(HttpMethod.Post, "/api/v2/orders", body: body, idempotencyKey: idempotencyKey ?? Connection.NewIdempotencyKey(), cancellationToken: cancellationToken);

    /// <summary>Get an order.</summary>
    /// <remarks>The full order. <c>cancel</c> says what cancelling costs now.</remarks>
    /// <param name="order">The order's id or your own <c>reference</c>.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Order> GetOrderAsync(string order, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Order>(HttpMethod.Get, Connection.Path("/api/v2/orders/{order}", order), cancellationToken: cancellationToken);

    /// <summary>Change an unpaid order.</summary>
    /// <remarks>Send only what changes. The answer is the order with its new price. A paid order cannot be changed.</remarks>
    /// <param name="order">The order's id or your own <c>reference</c>.</param>
    /// <param name="body">The request.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Order> UpdateOrderAsync(string order, OrderUpdate? body = null, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Order>(HttpMethod.Put, Connection.Path("/api/v2/orders/{order}", order), body: body ?? new(), cancellationToken: cancellationToken);

    /// <summary>Cancel an order.</summary>
    /// <remarks>
    /// <para>A paid order is cancelled and refunded in the same call, less the fee. <c>cancel</c> of the order shows the fee and the refund before you call.</para>
    /// <para>An unpaid order is deleted.</para>
    /// <para><c>waiting_for_courier</c>: the courier has not confirmed yet, so nothing is refunded yet. Send the same call later to get the refund.</para>
    /// <para>An order the courier cancelled is refunded with this call.</para>
    /// </remarks>
    /// <param name="order">The order's id or your own <c>reference</c>.</param>
    /// <param name="body">The request.</param>
    /// <param name="idempotencyKey">Your own key, to repeat this call safely after a restart. Without one the SDK makes it.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Cancellation> CancelOrderAsync(string order, OrderCancel? body = null, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Cancellation>(HttpMethod.Post, Connection.Path("/api/v2/orders/{order}/cancel", order), body: body ?? new(), idempotencyKey: idempotencyKey ?? Connection.NewIdempotencyKey(), cancellationToken: cancellationToken);

    /// <summary>Download the label.</summary>
    /// <remarks>The label of every parcel of the order in one file. Name more orders in <c>orders</c> to print them together.</remarks>
    /// <param name="order">The order's id or your own <c>reference</c>.</param>
    /// <param name="format"><c>zpl</c> is for label printers, <c>qr</c> for drop-off without a printer. Known values: <c>pdf</c>, <c>zpl</c>, <c>qr</c>.</param>
    /// <param name="size">Paper size. Empty means your account's setting. Known values: <see cref="T:Ecoparcel.Sdk.LabelSize"/>.</param>
    /// <param name="orders">More orders for the same file; repeat the parameter.</param>
    /// <param name="document"><c>customs_invoice</c> is the paper that travels with a parcel across the EU border. Known values: <c>label</c>, <c>customs_invoice</c>.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<byte[]> GetLabelAsync(string order, string? format = null, string? size = null, IReadOnlyList<string>? orders = null, string? document = null, CancellationToken cancellationToken = default) =>
        Connection.DownloadAsync(HttpMethod.Get, Connection.Path("/api/v2/orders/{order}/label", order), query: new() { ["format"] = format, ["size"] = size, ["orders"] = orders, ["document"] = document }, cancellationToken: cancellationToken);

    /// <summary>Pay an unpaid order.</summary>
    /// <remarks>
    /// <para>Pay from your balance, and from your saved card what the balance does not cover. The answer is the paid order with its <c>label</c>.</para>
    /// <para>Lockers: send the points your customer chose as <c>shipper_point</c> and <c>consignee_point</c>. An order that needs a point and has none is a 409.</para>
    /// <para>A refused payment is a 402: nothing is charged, and the order stays unpaid with the chosen points.</para>
    /// <para>202: the payment is not confirmed yet. Do not pay again, read the order.</para>
    /// </remarks>
    /// <param name="order">The order's id or your own <c>reference</c>.</param>
    /// <param name="body">The request.</param>
    /// <param name="idempotencyKey">Your own key, to repeat this call safely after a restart. Without one the SDK makes it.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<OrderReceipt> PayOrderAsync(string order, OrderPay? body = null, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<OrderReceipt>(HttpMethod.Post, Connection.Path("/api/v2/orders/{order}/pay", order), body: body ?? new(), idempotencyKey: idempotencyKey ?? Connection.NewIdempotencyKey(), cancellationToken: cancellationToken);

    /// <summary>Get a price.</summary>
    /// <remarks>
    /// <para>What a shipment costs with each service that can take it, cheapest first. No order is made.</para>
    /// <para>A country and a postcode are enough as an address. Works without a key too, at the price for a private customer: then send <c>shipper</c> and <c>parcels</c>, because a visitor has no defaults.</para>
    /// </remarks>
    /// <param name="body">The request.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Quote> GetQuoteAsync(QuoteCreate body, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Quote>(HttpMethod.Post, "/api/v2/quotes", body: body, isReadOnly: true, cancellationToken: cancellationToken);

    /// <summary>Find lockers for an order.</summary>
    /// <remarks>The lockers and parcel shops this order can use, within 10 km of each address, nearest first. Send the chosen <c>id</c>s when you pay.</remarks>
    /// <param name="order">The order's id or your own <c>reference</c>.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<ServicePoints> ListServicePointsAsync(string order, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<ServicePoints>(HttpMethod.Get, "/api/v2/service-points", query: new() { ["order"] = order }, cancellationToken: cancellationToken);

    /// <summary>Track a parcel.</summary>
    /// <remarks>Where a shipment is, parcel by parcel. Your own order needs only its code. For any other shipment, or without a key, add the <c>postcode</c> of either address.</remarks>
    /// <param name="code">Order id, parcel id or your own <c>reference</c>.</param>
    /// <param name="postcode">Postcode of either address. Only for a shipment that is not yours.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<Tracking> GetTrackingAsync(string code, string? postcode = null, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<Tracking>(HttpMethod.Get, Connection.Path("/api/v2/tracking/{code}", code), query: new() { ["postcode"] = postcode }, cancellationToken: cancellationToken);

    /// <summary>Delete a webhook.</summary>
    /// <remarks>Stop sending events to an address.</remarks>
    /// <param name="url">The address to stop sending to.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task DeleteWebhookAsync(string url, CancellationToken cancellationToken = default) =>
        Connection.SendAsync(HttpMethod.Delete, "/api/v2/webhooks", query: new() { ["url"] = url }, cancellationToken: cancellationToken);

    /// <summary>List webhooks.</summary>
    /// <remarks>Every address that receives events, newest first.</remarks>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<WebhookList> ListWebhooksAsync(CancellationToken cancellationToken = default) =>
        Connection.CallAsync<WebhookList>(HttpMethod.Get, "/api/v2/webhooks", cancellationToken: cancellationToken);

    /// <summary>Create a webhook.</summary>
    /// <remarks>
    /// <para>We POST an event to your address when something happens to an order. The answer holds the signing secret, shown only this once.</para>
    /// <para>Answer with a 2xx within 10 seconds. Anything else is tried again, up to five more times.</para>
    /// <para>Check the signature before you trust an event. It follows [Standard Webhooks](https://www.standardwebhooks.com/), with the headers <c>webhook-id</c>, <c>webhook-timestamp</c> and <c>webhook-signature</c>. Every SDK checks it in one call.</para>
    /// <para>The same event can arrive twice. Its <c>webhook-id</c> is the same both times.</para>
    /// <para>To change the events of an address, delete its webhook and create it again.</para>
    /// </remarks>
    /// <param name="body">The request.</param>
    /// <param name="cancellationToken">Stops the call, also while it waits to try again.</param>
    public Task<WebhookWithSecret> CreateWebhookAsync(WebhookCreate body, CancellationToken cancellationToken = default) =>
        Connection.CallAsync<WebhookWithSecret>(HttpMethod.Post, "/api/v2/webhooks", body: body, cancellationToken: cancellationToken);
}

internal static class Facts
{
    internal const string SdkVersion = "1.0.0";

    internal static readonly Dictionary<string, Type> WebhookEvents = new()
    {
        ["label.ready"] = typeof(LabelReadyEvent),
        ["order.booked"] = typeof(OrderBookedEvent),
        ["order.cancelled"] = typeof(OrderCancelledEvent),
        ["order.delivered"] = typeof(OrderDeliveredEvent),
        ["order.paid"] = typeof(OrderPaidEvent),
        ["order.refunded"] = typeof(OrderRefundedEvent),
        ["surcharge.added"] = typeof(SurchargeAddedEvent),
        ["tracking.updated"] = typeof(TrackingUpdatedEvent),
    };
}
