using Module.Api.Models;
using YourCompanyName.Product.Api.Models.Domain;

namespace Module.Api.Models.Requests;

/// <summary>
/// Request used by the MVC controller to create an order.
/// </summary>
public sealed class CreateOrderRequest
{
    /// <summary>
    /// Friendly customer reference.
    /// </summary>
    public string CustomerName { get; set; } = "Guest Customer";

    /// <summary>
    /// Nested order details.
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

/// <summary>
/// Nested details for an order request.
/// </summary>
public sealed class OrderFulfillmentDetails
{
    /// <summary>
    /// Business priority with an explicit non-default value.
    /// </summary>
    public int Priority { get; set; } = 5;

    /// <summary>
    /// Delivery address for the order.
    /// </summary>
    public ShippingAddress ShippingAddress { get; set; } = new();
}

/// <summary>
/// Nested address model.
/// </summary>
public sealed record ShippingAddress
{
    /// <summary>
    /// Street address.
    /// </summary>
    public string Line1 { get; init; } = "221B Baker Street";

    /// <summary>
    /// Destination city.
    /// </summary>
    public string City { get; init; } = "London";

    /// <summary>
    /// Destination country.
    /// </summary>
    public string Country { get; init; } = "UK";
}
