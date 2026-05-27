namespace Module.Api.Models.Responses;

/// <summary>
/// Response returned after an order is deleted.
/// </summary>
public sealed class DeleteOrderResponse
{
    /// <summary>
    /// Deleted order id.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Human-readable delete result.
    /// </summary>
    public string Message { get; set; } = "Order deleted successfully.";

    /// <summary>
    /// Indicates whether the order was deleted.
    /// </summary>
    public bool Deleted { get; set; } = true;
}
