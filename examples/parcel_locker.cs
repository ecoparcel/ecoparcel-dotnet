using Ecoparcel.Sdk;

/// <summary>Let the customer pick the lockers. With a production key this buys a real shipment.</summary>
internal static class ParcelLocker
{
    public static async Task Main()
    {
        using var client = new EcoparcelClient(Environment.GetEnvironmentVariable("ECOPARCEL_API_KEY"));
        var draft = await client.CreateOrderAsync(new()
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
            TransportationType = TransportationType.LockerToLocker,
        });
        var points = await client.ListServicePointsAsync(draft.Id);
        var (shipperPoint, consigneePoint) = (Choose(points.ShipperPoints), Choose(points.ConsigneePoints));
        var order = await client.PayOrderAsync(draft.Id, new()
        {
            ShipperPoint = shipperPoint.Id,
            ConsigneePoint = consigneePoint.Id,
            ExpectedTotal = draft.Price.Total,
        });
        Console.WriteLine($"{order.Id} {order.Status}: to {consigneePoint.Name}, {consigneePoint.Address}, {consigneePoint.City}");
    }

    /// <summary>Nearest first. Let your customer pick here.</summary>
    private static ServicePoint Choose(IReadOnlyList<ServicePoint> points) => points[0];
}
