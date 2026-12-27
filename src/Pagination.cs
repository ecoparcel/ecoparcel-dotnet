using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Ecoparcel.Sdk;

/// <summary>One page of a list.</summary>
/// <typeparam name="T">The rows.</typeparam>
public sealed class Page<T>
{
    /// <summary>The rows of this page.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>How many rows all pages hold.</summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }
}

/// <summary>Reads every row of a list.</summary>
public static class Pagination
{
    private const long PageSize = 100;

    /// <summary>Every row, reading pages as needed.</summary>
    /// <example><code>Pagination.AllAsync((limit, offset, token) => client.ListOrdersAsync(isPaid: true, limit: limit, offset: offset, cancellationToken: token))</code></example>
    /// <param name="readPage">Gets limit, offset and the cancellation token, and returns a page.</param>
    /// <param name="cancellationToken">Stops the reading.</param>
    public static async IAsyncEnumerable<T> AllAsync<T>(Func<long, long, CancellationToken, Task<Page<T>>> readPage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        Page<T> page;
        var offset = 0L;
        do
        {
            page = await readPage(PageSize, offset, cancellationToken).ConfigureAwait(false);
            foreach (var row in page.Items) yield return row;
            offset += page.Items.Count;
        }
        while (page.Items.Count > 0 && offset < page.Count);
    }
}
