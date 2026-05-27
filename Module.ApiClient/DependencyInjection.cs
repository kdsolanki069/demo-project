using Module.ApiClient.Abstractions;
using Module.ApiClient.Generated;
using Microsoft.Extensions.DependencyInjection;

namespace Module.ApiClient;

public static class DependencyInjection
{
    public static IHttpClientBuilder AddModuleApiClient(
        this IServiceCollection services,
        Action<ModuleApiClientOptions>? configure = null)
    {
        var options = new ModuleApiClientOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);
        services.AddTransient<IModuleClient, ModuleClient>();
        Generated.ModuleApiClient.ClientOptions = options;

        return services.AddHttpClient<IModuleApiClient, Generated.ModuleApiClient>(client =>
        {
            if (options.BaseAddress is not null)
            {
                client.BaseAddress = options.BaseAddress;
            }
        });
    }
}
