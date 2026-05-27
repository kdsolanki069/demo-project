using Module.ApiClient.Generated;

namespace Module.ApiClient.Abstractions;

public interface IModuleClient
{
    Task<ICollection<OrderResponse>> GetOrdersAsync(CancellationToken cancellationToken = default);

    Task<ICollection<OrderResponse>> GetOrdersMinimalAsync(CancellationToken cancellationToken = default);

    Task<OrderResponse> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

    Task<OrderResponse> ReplaceOrderAsync(int orderId, UpdateOrderRequest request, CancellationToken cancellationToken = default);

    Task<OrderResponse> UpdateOrderAsync(int orderId, PatchOrderRequest request, CancellationToken cancellationToken = default);

    Task<DeleteOrderResponse> DeleteOrderAsync(int orderId, CancellationToken cancellationToken = default);

}
