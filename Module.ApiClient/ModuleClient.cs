using Module.ApiClient.Abstractions;
using Module.ApiClient.Generated;

namespace Module.ApiClient;

public sealed class ModuleClient : IModuleClient
{
    private readonly IModuleApiClient _generatedClient;

    public ModuleClient(IModuleApiClient generatedClient)
    {
        _generatedClient = generatedClient;
    }

    public async Task<ICollection<OrderResponse>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.GetOrdersAsync(cancellationToken)).ConfigureAwait(false);
    }

    public async Task<ICollection<OrderResponse>> GetOrdersMinimalAsync(CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.GetOrdersMinimalAsync(cancellationToken)).ConfigureAwait(false);
    }

    public async Task<OrderResponse> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.GetOrderByIdAsync(orderId, cancellationToken)).ConfigureAwait(false);
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.CreateOrderAsync(request, cancellationToken)).ConfigureAwait(false);
    }

    public async Task<OrderResponse> ReplaceOrderAsync(int orderId, UpdateOrderRequest request, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.ReplaceOrderAsync(orderId, request, cancellationToken)).ConfigureAwait(false);
    }

    public async Task<OrderResponse> UpdateOrderAsync(int orderId, PatchOrderRequest request, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.UpdateOrderAsync(orderId, request, cancellationToken)).ConfigureAwait(false);
    }

    public async Task<DeleteOrderResponse> DeleteOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => _generatedClient.DeleteOrderAsync(orderId, cancellationToken)).ConfigureAwait(false);
    }

  

    private static async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (GeneratedApiException<ProblemDetails> exception)
        {
            var message = exception.Result?.Title ?? exception.Message;
            throw new ModuleApiException(message, exception.StatusCode, exception.Result, exception);
        }
        catch (GeneratedApiException exception)
        {
            throw new ModuleApiException(exception.Message, exception.StatusCode, null, exception);
        }
    }

    private static async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action().ConfigureAwait(false);
        }
        catch (GeneratedApiException<ProblemDetails> exception)
        {
            var message = exception.Result?.Title ?? exception.Message;
            throw new ModuleApiException(message, exception.StatusCode, exception.Result, exception);
        }
        catch (GeneratedApiException exception)
        {
            throw new ModuleApiException(exception.Message, exception.StatusCode, null, exception);
        }
    }
}
