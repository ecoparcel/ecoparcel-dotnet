using Microsoft.Extensions.DependencyInjection;

namespace Ecoparcel.Sdk;

/// <summary>Registers the client for dependency injection.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Add an <see cref="EcoparcelClient"/> backed by IHttpClientFactory.</summary>
    /// <param name="services">The services of the application.</param>
    /// <param name="apiKey">Your key. Keep it on the server.</param>
    /// <param name="baseUrl">Another address of the API: https, or http on this machine.</param>
    /// <param name="timeout">The limit of one attempt and the longest wait before a retry, 90 seconds by default.</param>
    /// <param name="retries">How often a call that is safe to repeat is sent again, zero to five.</param>
    public static IHttpClientBuilder AddEcoparcel(this IServiceCollection services, string? apiKey = null, string baseUrl = EcoparcelClient.DefaultBaseUrl,
        TimeSpan? timeout = null, int retries = 2) =>
        services.AddHttpClient("Ecoparcel", http => http.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(() => Connection.CreateHandler())
            .RemoveAllLoggers()
            .AddTypedClient(http => new EcoparcelClient(apiKey, baseUrl, timeout, retries, http));
}
