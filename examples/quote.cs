using Ecoparcel.Sdk;

/// <summary>Print the price of every service. No order is made.</summary>
internal static class QuoteShipment
{
    public static async Task Main()
    {
        using var client = new EcoparcelClient(Environment.GetEnvironmentVariable("ECOPARCEL_API_KEY"));
        var quote = await client.GetQuoteAsync(new()
        {
            Shipper = new() { Country = "ES", Postcode = "28013" },
            Consignee = new() { Country = "DE", Postcode = "10115" },
            Parcels = [new() { Weight = 2, Length = 30, Width = 20, Height = 10 }],
        });
        foreach (var service in quote.Services)
        {
            var days = $"{service.TransitDaysMin}-{service.TransitDaysMax}";
            Console.WriteLine($"{service.TransportationType} {service.Variant}: {service.Price.Total} EUR, {days} working days");
        }
        foreach (var refused in quote.Unavailable) Console.WriteLine($"{refused.TransportationType ?? "Every service"}: {refused.Message}");
    }
}
