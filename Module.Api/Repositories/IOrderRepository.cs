using Module.Api.Models.Requests;
using Module.Api.Models.Responses;

namespace Module.Api.Repositories;

public interface IOrderRepository
{
    IReadOnlyCollection<OrderResponse> GetAll();

    OrderResponse? GetById(int orderId);

    AddOrderResult Add(CreateOrderRequest request);

    OrderResponse? Replace(int orderId, UpdateOrderRequest request);

    OrderResponse? Update(int orderId, PatchOrderRequest request);

    bool Delete(int orderId);
}
