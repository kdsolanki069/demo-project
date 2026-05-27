using Module.Api.Models;
using YourCompanyName.Product.Api.Models.Domain;

namespace Module.Api.Models.Requests;

/// <summary>
/// Request used to replace an existing order.
/// </summary>
public sealed class UpdateOrderRequest
{
    /// <summary>
    /// Friendly customer reference.
    /// </summary>
    public string CustomerName { get; set; } = "Guest Customer";

    /// <summary>
    /// Current order status.
    /// </summary>
    public string Status { get; set; } = "Accepted";

    /// <summary>
    /// Replacement order fulfillment details.
    /// </summary>
    public OrderFulfillmentDetails Details { get; set; } = new();

    /// <summary>
    /// Generic metadata envelope that wraps a long-namespace model.
    /// </summary>
    public GenericEnvelope<ProductCatalogReference> DomainMetadata { get; set; } = new()
    {
        Value = new ProductCatalogReference()
    };
}
