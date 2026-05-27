using System.Text.Json.Serialization;
using Module.Api.Models;
using Module.Api.Models.Requests;
using Module.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using YourCompanyName.Product.Api.Models.Domain;

namespace Module.Api.Serialization;

[JsonSerializable(typeof(CreateOrderRequest))]
[JsonSerializable(typeof(UpdateOrderRequest))]
[JsonSerializable(typeof(PatchOrderRequest))]
[JsonSerializable(typeof(OrderFulfillmentDetails))]
[JsonSerializable(typeof(ShippingAddress))]
[JsonSerializable(typeof(OrderResponse))]
[JsonSerializable(typeof(OrderResponse[]))]
[JsonSerializable(typeof(IReadOnlyCollection<OrderResponse>))]
[JsonSerializable(typeof(DeleteOrderResponse))]
[JsonSerializable(typeof(OrderSummary))]
[JsonSerializable(typeof(GenericEnvelope<ProductCatalogReference>))]
[JsonSerializable(typeof(GenericEnvelope<ShippingAddress>))]
[JsonSerializable(typeof(ProductCatalogReference))]
[JsonSerializable(typeof(ProblemDetails))]
[JsonSerializable(typeof(ValidationProblemDetails))]
[JsonSerializable(typeof(Dictionary<string, string[]>))]
[JsonSerializable(typeof(Dictionary<string, object?>))]
public partial class ApiJsonSerializerContext : JsonSerializerContext
{
}
