[![Ecoparcel](https://raw.githubusercontent.com/ecoparcel/ecoparcel-dotnet/main/.github/ecoparcel.png)](https://www.ecoparcel.eu/)

# Ecoparcel for .NET

[![CI](https://github.com/ecoparcel/ecoparcel-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/ecoparcel/ecoparcel-dotnet/actions/workflows/ci.yml) [![Licence: MIT](https://img.shields.io/badge/licence-MIT-green.svg)](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/LICENSE)

[Ecoparcel](https://www.ecoparcel.eu/) · [Developer docs](https://www.ecoparcel.eu/docs/) · [API reference](https://www.ecoparcel.eu/docs/api/) · [All SDKs](https://www.ecoparcel.eu/docs/sdk/)

Ecoparcel is a courier for parcels and pallets across Europe. This SDK has one method for each of the 24 calls of the Ecoparcel API v2. .NET 8 or newer; the only dependency is `Microsoft.Extensions.Http`.

```bash
dotnet add package Ecoparcel.Sdk
```

## Quickstart

One call creates the order, pays for it and returns the label.

```csharp
using var client = new EcoparcelClient(Environment.GetEnvironmentVariable("ECOPARCEL_API_KEY"));
var order = await client.CreateOrderAsync(new()
{
    Shipper = new()
    {
        ContactName = "Carlos Moreno",
        Address = "Calle Mayor 5",
        City = "Madrid",
        Postcode = "28013",
        Country = "ES",
        Phone = "+34910000000",
        Email = "shop@example.com",
    },
    Consignee = new()
    {
        ContactName = "Erika Mustermann",
        Address = "Invalidenstr. 117",
        City = "Berlin",
        Postcode = "10115",
        Country = "DE",
        Phone = "+4930000000",
        Email = "erika@example.com",
    },
    Parcels = [new() { Weight = 2, Length = 30, Width = 20, Height = 10, Description = "Books", Value = "45.00" }],
    Currency = "EUR",
    Reference = "1042",
    Pay = true,
});
if (order.Label is not null) await File.WriteAllBytesAsync($"{order.Id}.pdf", Convert.FromBase64String(order.Label));
Console.WriteLine($"{order.Id} {order.Status} {order.Price.Total} {order.TrackingUrl}");
```

- **Key.** Create it on ecoparcel.eu under My Integrations, API, and keep it on your server.
- **Sandbox key** (`ecp_test_...`): every call answers with an example. Nothing is booked or charged. Start here.
- **Production key** (`ecp_live_...`): this order is real, and it is paid from your balance, then from your saved card.
- **No double orders.** The same `reference` again returns the first order and charges nothing.
- **Defaults.** You may leave out the sender when your account has a default one in My Addresses, and the parcels, or part of a parcel, when it has a default package in My Packages. Without that default the error names what is missing.

## Calls

Wherever a call takes an `order`, pass our order id or your own `reference`.

| Call | What it does |
|---|---|
| `client.GetQuoteAsync(new() {...})` | Get a price. No order is made |
| `client.CreateOrderAsync(new() {...})` | Create an order, and pay for it with `Pay = true` |
| `client.GetOrderAsync(order)` | Get one order |
| `client.ListOrdersAsync(...)` | List and search orders |
| `client.CancelOrderAsync(order)` | Cancel an order and refund it |
| `client.GetLabelAsync(order)` | Download the label file |
| `client.GetTrackingAsync(code)` | Track a shipment |
| `client.ListServicePointsAsync(order)` | Lockers and parcel shops for an order |
| `client.FindAddressesAsync(query)` | Find an address and its coordinates |
| `client.UpdateOrderAsync(order, new() {...})` | Change an unpaid order |
| `client.PayOrderAsync(order, new() {...})` | Pay an unpaid order |
| `client.ListPackagesAsync()` | List the packages of My Packages |
| `client.CreatePackageAsync(new() {...})` | Save a package |
| `client.UpdatePackageAsync(packageId, new() {...})` | Change a package |
| `client.DeletePackageAsync(packageId)` | Delete a package |
| `client.EstimateParcelsAsync(new() { Items = [...] })` | Which parcels your products travel in |
| `client.ListAddressesAsync(...)` | List the addresses of My Addresses |
| `client.CreateAddressAsync(new() {...})` | Save an address |
| `client.UpdateAddressAsync(addressId, new() {...})` | Change a saved address |
| `client.DeleteAddressAsync(addressId)` | Delete a saved address |
| `client.GetBalanceAsync()` | Your balance and what a payment can use |
| `client.ListWebhooksAsync()` | List webhooks |
| `client.CreateWebhookAsync(new() { Url = ..., Events = [...] })` | Add a webhook. Its `secret` is shown once |
| `client.DeleteWebhookAsync(url)` | Remove a webhook |

## Recipes

Each file runs on its own and reads the key from `ECOPARCEL_API_KEY`, for example `dotnet run --project examples --property:Recipe=quote`.

- [quickstart](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/examples/quickstart.cs): create an order, pay for it and save the label
- [quote](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/examples/quote.cs): a price without an order
- [parcel_locker](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/examples/parcel_locker.cs): let your customer pick a locker
- [track](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/examples/track.cs): where a shipment is
- [webhooks](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/examples/webhooks.cs): check the signature and handle each event once
- [errors](https://github.com/ecoparcel/ecoparcel-dotnet/blob/main/examples/errors.cs): what to do after each refusal

## Good to know

- **Input and answers.** Typed classes in `Ecoparcel.Sdk`. Properties are the API's fields in PascalCase: `tracking_url` is `TrackingUrl`. Known values are constants, such as `TransportationType.LockerToLocker`. Every call is asynchronous and takes a `CancellationToken`.
- **Label.** `order.Label` is the PDF as base64. An unpaid order has no label, and a paid one has none when the label took longer than 60 seconds: then call `client.GetLabelAsync(order.Id)` later.
- **Currency.** Values are in EUR unless the call names another currency: `Currency = "PLN"` on a quote, an order or a parcel estimate means every value sent in that call is in that currency, and a quote answers its prices in it too. Payments are always in EUR.
- **Errors.** Every refusal is an `ApiException` with `Code`, `Message`, `Field`, `Errors`, `Details`, `Status` and `RequestId`. `Errors` lists every wrong or missing field. Catch a class (`ValidationException`, `PriceChangedException`, `PaymentException`, `RateLimitException`) or compare `Code`. A call that got no answer throws `TransportException`, or its subclass `RequestTimeoutException`.
- **Retries.** A failed call is sent again up to two times, only where that is safe: nothing is ordered or charged twice. Each attempt waits up to 90 seconds, because an order waits up to 60 for its label. Change both with `new EcoparcelClient(key, timeout: ..., retries: ...)`.
- **Lists.** `Pagination.AllAsync((limit, offset, token) => client.ListOrdersAsync(isPaid: true, limit: limit, offset: offset, cancellationToken: token))` walks every page.
- **Webhooks.** `Webhook.Verify(bytes, headers, secret)` checks the signature and returns the event. Give it the raw bytes of the request body, not parsed JSON; in ASP.NET Core pass `Request.Headers` as it is. A message older than five minutes is refused.
- **Dependency injection.** `services.AddEcoparcel(apiKey)` registers `EcoparcelClient` on `IHttpClientFactory`.
- **Anything else.** `client.RequestAsync(HttpMethod.Get, "/api/v2/...")` calls a path this version does not know yet.
