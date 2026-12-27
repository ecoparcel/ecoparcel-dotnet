using Ecoparcel.Sdk;

/// <summary>Usage: <c>dotnet run --project examples --property:Recipe=track K7M2QX</c>, with a postcode after it for a shipment that is not yours.</summary>
internal static class Track
{
    public static async Task Main(string[] arguments)
    {
        using var client = new EcoparcelClient(Environment.GetEnvironmentVariable("ECOPARCEL_API_KEY"));
        var tracking = await client.GetTrackingAsync(arguments[0], postcode: arguments.ElementAtOrDefault(1));
        foreach (var parcel in tracking.Parcels)
        {
            var latest = parcel.Events.Count > 0 ? parcel.Events[0].Description : "No events yet";
            Console.WriteLine($"{parcel.ParcelId} {parcel.Status}: {latest}");
        }
    }
}
