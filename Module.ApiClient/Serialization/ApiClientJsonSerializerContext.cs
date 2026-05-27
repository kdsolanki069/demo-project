using System.Text.Json.Serialization;
using Module.ApiClient.Generated;

namespace Module.ApiClient.Serialization;

[JsonSerializable(typeof(CreateOrderRequest))]
[JsonSerializable(typeof(DeleteOrderResponse))]
[JsonSerializable(typeof(OrderFulfillmentDetails))]
[JsonSerializable(typeof(OrderResponse))]
[JsonSerializable(typeof(OrderResponse[]))]
[JsonSerializable(typeof(ICollection<OrderResponse>))]
[JsonSerializable(typeof(OrderSummary))]
[JsonSerializable(typeof(PatchOrderRequest))]
[JsonSerializable(typeof(ProblemDetails))]
[JsonSerializable(typeof(ProductCatalogReference))]
[JsonSerializable(typeof(ProductCatalogReferenceGenericEnvelope))]
[JsonSerializable(typeof(ShippingAddress))]
[JsonSerializable(typeof(ShippingAddressGenericEnvelope))]
[JsonSerializable(typeof(UpdateOrderRequest))]
public partial class ApiClientJsonSerializerContext : JsonSerializerContext
{

}
