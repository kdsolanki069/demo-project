using Module.Api.Models;
using YourCompanyName.Product.Api.Models.Domain;

namespace Module.Api.Models.Requests;

/// <summary>
/// Request used to partially update an existing order.
/// </summary>
public sealed class PatchOrderRequest
{
    /// <summary>
    /// Optional customer reference.
    /// </summary>
    public string? CustomerName { get; set; }

    /// <summary>
    /// Optional order status.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Optional fulfillment details.
    /// </summary>
    public OrderFulfillmentDetails? Details { get; set; }

    /// <summary>
    /// Optional domain metadata.
    /// </summary>
    public GenericEnvelope<ProductCatalogReference>? DomainMetadata { get; set; }
}
