using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ecoparcel.Sdk;

/// <summary>Base of every failed call.</summary>
public abstract class EcoparcelException(string message, Exception? innerException = null) : Exception(message, innerException)
{
    /// <summary>The key the write was sent with. Pass it again to repeat the write safely.</summary>
    public string? IdempotencyKey { get; internal set; }
}

/// <summary>No usable answer. A write may have reached the API: repeat it only with the same IdempotencyKey.</summary>
public class TransportException(string message, Exception? innerException = null) : EcoparcelException(message, innerException);

/// <summary>No answer within the timeout.</summary>
public sealed class RequestTimeoutException(string message, Exception? innerException = null) : TransportException(message, innerException);

/// <summary>A success status with a body that does not match the contract.</summary>
public sealed class InvalidResponseException(string message, Exception? innerException = null) : EcoparcelException(message, innerException);

/// <summary>The delivery is not from Ecoparcel, was changed, or is too old.</summary>
public sealed class WebhookVerificationException(string message, Exception? innerException = null) : EcoparcelException(message, innerException);

/// <summary>One wrong or missing field.</summary>
/// <param name="Field">Its path, such as <c>parcels.0.value</c>.</param>
/// <param name="Message">What is wrong and what to do.</param>
public sealed record FieldProblem([property: JsonPropertyName("field")] string Field, [property: JsonPropertyName("message")] string Message);

/// <summary>What the API said when it refused a call.</summary>
/// <param name="Status">The HTTP status.</param>
/// <param name="Code">The exact reason.</param>
/// <param name="Message">A sentence for a person.</param>
/// <param name="Field">The field that is wrong.</param>
/// <param name="Errors">Every wrong or missing field.</param>
/// <param name="RequestId">The id support asks for.</param>
/// <param name="Details">More about this reason.</param>
/// <param name="RetryAfter">How long the API asks to wait.</param>
public sealed record ApiError(int Status, string Code, string Message, string? Field, IReadOnlyList<FieldProblem> Errors, string? RequestId,
    IReadOnlyDictionary<string, JsonElement> Details, TimeSpan? RetryAfter);

/// <summary>The API refused the call. Branch on the class, or on Code for one exact reason.</summary>
public class ApiException(ApiError error) : EcoparcelException(error.Message)
{
    /// <summary>The HTTP status.</summary>
    public int Status => error.Status;

    /// <summary>The exact reason, such as <c>insufficient_balance</c>.</summary>
    public string Code => error.Code;

    /// <summary>The field that is wrong.</summary>
    public string? Field => error.Field;

    /// <summary>Every wrong or missing field.</summary>
    public IReadOnlyList<FieldProblem> Errors => error.Errors;

    /// <summary>The id support asks for.</summary>
    public string? RequestId => error.RequestId;

    /// <summary>More about this reason, such as the new total after a price change.</summary>
    public IReadOnlyDictionary<string, JsonElement> Details => error.Details;

    /// <summary>How long the API asks to wait.</summary>
    public TimeSpan? RetryAfter => error.RetryAfter;

    /// <summary>The exception with its code, status and request id, for logs.</summary>
    public override string ToString() => $"[{Code}, HTTP {Status}, {RequestId}] {base.ToString()}";

    /// <summary>The typed exception of a response that is not a success.</summary>
    internal static ApiException From(Response response)
    {
        var error = ReadError(response);
        return error.Code switch
        {
            "idempotency_conflict" or "idempotency_in_progress" => new IdempotencyException(error),
            "price_changed" => new PriceChangedException(error),
            _ => FromStatus(error),
        };
    }

    /// <summary>A code this version does not know falls back to its status.</summary>
    private static ApiException FromStatus(ApiError error) => error.Status switch
    {
        400 => new BadRequestException(error),
        401 => new AuthenticationException(error),
        402 => new PaymentException(error),
        403 => new PermissionDeniedException(error),
        404 => new NotFoundException(error),
        409 => new ConflictException(error),
        422 => new ValidationException(error),
        429 => new RateLimitException(error),
        >= 500 => new ServerException(error),
        _ => new ApiException(error),
    };

    private static ApiError ReadError(Response response)
    {
        var envelope = Envelope(response.Body);
        string? Text(string name) => envelope.TryGetValue(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        var details = envelope.TryGetValue("details", out var found) && found.ValueKind == JsonValueKind.Object ? Fields(found) : [];
        var problems = envelope.TryGetValue("errors", out var listed) && listed.ValueKind == JsonValueKind.Array ? listed.Deserialize<List<FieldProblem>>()! : [];
        return new ApiError(response.Status, Text("code") ?? "unexpected_response", Text("message") ?? $"HTTP {response.Status} without an error body.",
            Text("field"), problems, Text("request_id") ?? response.Header("Request-Id"), details, response.ServerWait);
    }

    /// <summary>The fields of the error object, none when the answer did not come from the API.</summary>
    private static Dictionary<string, JsonElement> Envelope(byte[] body)
    {
        try
        {
            var root = JsonSerializer.Deserialize<JsonElement>(body);
            var isEnvelope = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.String;
            return isEnvelope ? Fields(root.GetProperty("error")) : [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static Dictionary<string, JsonElement> Fields(JsonElement value) => value.Deserialize<Dictionary<string, JsonElement>>()!;
}

/// <summary>400: the request could not be read, or it lacks an Idempotency-Key.</summary>
public sealed class BadRequestException(ApiError error) : ApiException(error);

/// <summary>401: the key is missing, wrong, expired or revoked.</summary>
public sealed class AuthenticationException(ApiError error) : ApiException(error);

/// <summary>402: the balance is too low or the payment was refused. Nothing was charged.</summary>
public sealed class PaymentException(ApiError error) : ApiException(error);

/// <summary>403: the key may not do this: a missing scope, or a secret key sent from a web page.</summary>
public sealed class PermissionDeniedException(ApiError error) : ApiException(error);

/// <summary>404: nothing with this id belongs to the account.</summary>
public sealed class NotFoundException(ApiError error) : ApiException(error);

/// <summary>409: the state of the resource does not allow this.</summary>
public class ConflictException(ApiError error) : ApiException(error);

/// <summary>409: the Idempotency-Key was used for another request, or its first request is still running.</summary>
public sealed class IdempotencyException(ApiError error) : ConflictException(error);

/// <summary>409: the price is no longer the expected total. Nothing was charged; Details holds the new price.</summary>
public sealed class PriceChangedException(ApiError error) : ConflictException(error);

/// <summary>422: a field is wrong (see Field), or no service covers the route.</summary>
public sealed class ValidationException(ApiError error) : ApiException(error);

/// <summary>429: too many requests. RetryAfter says how long to wait.</summary>
public sealed class RateLimitException(ApiError error) : ApiException(error);

/// <summary>5xx: something failed on our side. Read the resource before you repeat a write without a key.</summary>
public sealed class ServerException(ApiError error) : ApiException(error);
