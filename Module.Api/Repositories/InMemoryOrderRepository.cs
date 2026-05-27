using Module.Api.Models;
using Module.Api.Models.Requests;
using Module.Api.Models.Responses;

namespace Module.Api.Repositories;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<OrderResponse> _orders = new()
    {
        CreateSeedOrder(1001, "Ada Lovelace", "Accepted", "seed-1001", "1 Loop", "Pune", "India"),
        CreateSeedOrder(1002, "Grace Hopper", "Processing", "seed-1002", "2 Compiler Road", "Arlington", "USA"),
        CreateSeedOrder(1003, "Alan Turing", "ReadyToShip", "seed-1003", "3 Logic Lane", "Manchester", "UK")
    };

    private readonly object _syncRoot = new();
    private int _nextOrderId = 1004;

    public IReadOnlyCollection<OrderResponse> GetAll()
    {
        lock (_syncRoot)
        {
            return _orders.Select(Clone).ToArray();
        }
    }

    public OrderResponse? GetById(int orderId)
    {
        lock (_syncRoot)
        {
            var order = _orders.FirstOrDefault(item => item.OrderId == orderId);
            return order is null ? null : Clone(order);
        }
    }

    public AddOrderResult Add(CreateOrderRequest request)
    {
        lock (_syncRoot)
        {
            if (_orders.Any(order => IsDuplicate(order, request)))
            {
                return AddOrderResult.Duplicate();
            }

            var order = BuildOrder(_nextOrderId++, "Accepted", request.CustomerName, request.DomainMetadata.CorrelationId, request.Details.ShippingAddress);
            _orders.Add(order);
            return AddOrderResult.Created(Clone(order));
        }
    }

    public OrderResponse? Replace(int orderId, UpdateOrderRequest request)
    {
        lock (_syncRoot)
        {
            var index = _orders.FindIndex(item => item.OrderId == orderId);
            if (index < 0)
            {
                return null;
            }

            var replacement = BuildOrder(orderId, request.Status, request.CustomerName, request.DomainMetadata.CorrelationId, request.Details.ShippingAddress);
            _orders[index] = replacement;
            return Clone(replacement);
        }
    }

    public OrderResponse? Update(int orderId, PatchOrderRequest request)
    {
        lock (_syncRoot)
        {
            var order = _orders.FirstOrDefault(item => item.OrderId == orderId);
            if (order is null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(request.CustomerName))
            {
                order.Summary.CustomerName = request.CustomerName;
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                order.Status = request.Status;
            }

            if (request.Details?.ShippingAddress is not null)
            {
                order.Summary.Shipping.Value = request.Details.ShippingAddress;
            }

            if (request.DomainMetadata is not null)
            {
                order.Summary.Shipping.CorrelationId = request.DomainMetadata.CorrelationId;
            }

            return Clone(order);
        }
    }

    public bool Delete(int orderId)
    {
        lock (_syncRoot)
        {
            var order = _orders.FirstOrDefault(item => item.OrderId == orderId);
            return order is not null && _orders.Remove(order);
        }
    }

    private static OrderResponse CreateSeedOrder(
        int orderId,
        string customerName,
        string status,
        string correlationId,
        string line1,
        string city,
        string country)
    {
        return BuildOrder(orderId, status, customerName, correlationId, new ShippingAddress
        {
            Line1 = line1,
            City = city,
            Country = country
        });
    }

    private static OrderResponse BuildOrder(
        int orderId,
        string status,
        string customerName,
        string correlationId,
        ShippingAddress shippingAddress)
    {
        return new OrderResponse
        {
            OrderId = orderId,
            Status = status,
            Summary = new OrderSummary
            {
                CustomerName = customerName,
                Shipping = new GenericEnvelope<ShippingAddress>
                {
                    CorrelationId = correlationId,
                    Value = shippingAddress
                }
            }
        };
    }

    private static OrderResponse Clone(OrderResponse order)
    {
        return new OrderResponse
        {
            OrderId = order.OrderId,
            Status = order.Status,
            Summary = new OrderSummary
            {
                CustomerName = order.Summary.CustomerName,
                Shipping = new GenericEnvelope<ShippingAddress>
                {
                    CorrelationId = order.Summary.Shipping.CorrelationId,
                    Value = order.Summary.Shipping.Value
                }
            }
        };
    }

    private static bool IsDuplicate(OrderResponse order, CreateOrderRequest request)
    {
        var existingAddress = order.Summary.Shipping.Value;
        var requestedAddress = request.Details.ShippingAddress;

        return TextEquals(order.Summary.CustomerName, request.CustomerName)
            && TextEquals(existingAddress?.Line1, requestedAddress.Line1)
            && TextEquals(existingAddress?.City, requestedAddress.City)
            && TextEquals(existingAddress?.Country, requestedAddress.Country);
    }

    private static bool TextEquals(string? left, string? right)
    {
        return string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
