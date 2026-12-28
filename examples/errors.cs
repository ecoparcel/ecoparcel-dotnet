using Ecoparcel.Sdk;

/// <summary>Handle each refusal by its class. With a production key this buys a real shipment.</summary>
internal static class Errors
{
    private static readonly OrderCreate Order = new()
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
        ExpectedTotal = "12.40",
        Pay = true,
    };

    public static async Task Main()
    {
        using var client = new EcoparcelClient(Environment.GetEnvironmentVariable("ECOPARCEL_API_KEY"));
        Console.WriteLine(await OrderOrExplainAsync(client));
    }

    /// <summary>Order, or say what to do next.</summary>
    private static async Task<string> OrderOrExplainAsync(EcoparcelClient client)
    {
        try
        {
            var order = await client.CreateOrderAsync(Order);
            return $"{order.Id} is {order.Status}.";
        }
        catch (ValidationException error)
        {
            return error.Errors.Count == 0 ? error.Message : string.Join("\n", error.Errors.Select(problem => $"{problem.Field}: {problem.Message}"));
        }
        catch (PriceChangedException error)
        {
            return $"Nothing was charged. The price is now {error.Details["total"]} EUR: ask before you pay it.";
        }
        catch (PaymentException error)
        {
            return $"Not paid. {error.Message}";
        }
        catch (RateLimitException error)
        {
            return $"Too many requests. Run this again in {error.RetryAfter?.TotalSeconds ?? 60:0} seconds.";
        }
        catch (TransportException)
        {
            return "No answer. Run this again: the same reference does not order twice.";
        }
        catch (ApiException error)
        {
            return $"{error.Code}: {error.Message} Request id for support: {error.RequestId}";
        }
    }
}
