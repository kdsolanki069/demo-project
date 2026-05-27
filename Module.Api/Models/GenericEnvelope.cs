namespace Module.Api.Models;

/// <summary>
/// Generic envelope used to prove the API can describe both class and record payloads.
/// </summary>
public sealed class GenericEnvelope<T>
{
    /// <summary>
    /// Correlation id returned with the wrapped payload.
    /// </summary>
    public string CorrelationId { get; set; } = "module-correlation";

    /// <summary>
    /// The wrapped request or response model.
    /// </summary>
    public T? Value { get; set; }
}
