using Module.Api.Models.Requests;
using Module.Api.Models.Responses;
using Module.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Module.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Produces("application/json")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;

    public OrdersController(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    /// <summary>
    /// Gets all orders from the module list.
    /// </summary>
    /// <returns>The current dummy order list.</returns>
    [HttpGet(Name = "GetOrders")]
    [ProducesResponseType(typeof(IReadOnlyCollection<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<IReadOnlyCollection<OrderResponse>> GetOrders()
    {
        return Ok(_orderRepository.GetAll());
    }

    /// <summary>
    /// Gets a single order by id.
    /// </summary>
    /// <param name="id">Order id.</param>
    /// <returns>The matching order.</returns>
    [HttpGet("{id:int}", Name = "GetOrderById")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<OrderResponse> GetOrderById(int id)
    {
        var order = _orderRepository.GetById(id);
        return order is null ? NotFound(CreateProblem("Order not found", $"Order '{id}' was not found.", StatusCodes.Status404NotFound)) : Ok(order);
    }

    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="request">Order information with nested details.</param>
    /// <returns>The accepted order response.</returns>
    [HttpPost(Name = "CreateOrder")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<OrderResponse> CreateOrder(CreateOrderRequest request)
    {
        var validationProblem = ValidateCustomer(request.CustomerName);
        if (validationProblem is not null)
        {
            return BadRequest(validationProblem);
        }

        var addResult = _orderRepository.Add(request);
        if (addResult.IsDuplicate)
        {
            return Conflict(CreateProblem(
                "Duplicate order",
                "An order already exists for the same customer and shipping address.",
                StatusCodes.Status409Conflict));
        }

        var response = addResult.Order!;

        return CreatedAtAction(nameof(GetOrderById), new { id = response.OrderId }, response);
    }

    /// <summary>
    /// Replaces an existing order.
    /// </summary>
    /// <param name="id">Order id.</param>
    /// <param name="request">Replacement order data.</param>
    /// <returns>The replaced order.</returns>
    [HttpPut("{id:int}", Name = "ReplaceOrder")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<OrderResponse> ReplaceOrder(int id, UpdateOrderRequest request)
    {
        var validationProblem = ValidateCustomer(request.CustomerName);
        if (validationProblem is not null)
        {
            return BadRequest(validationProblem);
        }

        var order = _orderRepository.Replace(id, request);
        return order is null ? NotFound(CreateProblem("Order not found", $"Order '{id}' was not found.", StatusCodes.Status404NotFound)) : Ok(order);
    }

    /// <summary>
    /// Updates selected fields on an existing order.
    /// </summary>
    /// <param name="id">Order id.</param>
    /// <param name="request">Partial order data.</param>
    /// <returns>The updated order.</returns>
    [HttpPatch("{id:int}", Name = "UpdateOrder")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<OrderResponse> UpdateOrder(int id, PatchOrderRequest request)
    {
        var order = _orderRepository.Update(id, request);
        return order is null ? NotFound(CreateProblem("Order not found", $"Order '{id}' was not found.", StatusCodes.Status404NotFound)) : Ok(order);
    }

    /// <summary>
    /// Deletes an existing order.
    /// </summary>
    /// <param name="id">Order id.</param>
    [HttpDelete("{id:int}", Name = "DeleteOrder")]
    [ProducesResponseType(typeof(DeleteOrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<DeleteOrderResponse> DeleteOrder(int id)
    {
        return _orderRepository.Delete(id)
            ? Ok(new DeleteOrderResponse
            {
                OrderId = id,
                Message = $"Order '{id}' deleted successfully.",
                Deleted = true
            })
            : NotFound(CreateProblem("Order not found", $"Order '{id}' was not found.", StatusCodes.Status404NotFound));
    }

    private static ProblemDetails? ValidateCustomer(string customerName)
    {
        return string.IsNullOrWhiteSpace(customerName)
            ? CreateProblem("Invalid order", "CustomerName is required.", StatusCodes.Status400BadRequest)
            : null;
    }

    private static ProblemDetails CreateProblem(string title, string detail, int statusCode)
    {
        return new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = statusCode,
            Type = $"https://httpstatuses.com/{statusCode}"
        };
    }
}
