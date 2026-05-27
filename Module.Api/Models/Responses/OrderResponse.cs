using Module.Api.Models;
using Module.Api.Models.Requests;

namespace Module.Api.Models.Responses;

/// <summary>
/// Response returned after an order is created.
/// </summary>
public sealed class OrderResponse
{
    /// <summary>
    /// Server order id.
    /// </summary>
    public int OrderId { get; set; } = 1000;

    /// <summary>
    /// Current order status.
    /// </summary>
    public string Status { get; set; } = "Accepted";

    /// <summary>
    /// Nested order summary.
    /// </summary>
    public OrderSummary Summary { get; set; } = new();
}

/// <summary>
/// Nested summary for the order response.
/// </summary>
public sealed class OrderSummary
{
    /// <summary>
    /// Customer echoed from the request.
    /// </summary>
    public string CustomerName { get; set; } = "Guest Customer";

    /// <summary>
    /// Wrapped shipping address to demonstrate generics over records.
    /// </summary>
    public GenericEnvelope<ShippingAddress> Shipping { get; set; } = new();
}
