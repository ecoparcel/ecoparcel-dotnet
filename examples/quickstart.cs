using Ecoparcel.Sdk;

/// <summary>Create an order, pay for it and save the label. With a production key this buys a real shipment.</summary>
internal static class Quickstart
{
    public static async Task Main()
    {
        // quickstart:start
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
        // quickstart:end
    }
}
