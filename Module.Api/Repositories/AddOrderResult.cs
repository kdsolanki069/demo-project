using Module.Api.Models.Responses;

namespace Module.Api.Repositories;

public sealed class AddOrderResult
{
    private AddOrderResult(OrderResponse? order, bool isDuplicate)
    {
        Order = order;
        IsDuplicate = isDuplicate;
    }

    public OrderResponse? Order { get; }

    public bool IsDuplicate { get; }

    public static AddOrderResult Created(OrderResponse order)
    {
        return new AddOrderResult(order, isDuplicate: false);
    }

    public static AddOrderResult Duplicate()
    {
        return new AddOrderResult(order: null, isDuplicate: true);
    }
}
