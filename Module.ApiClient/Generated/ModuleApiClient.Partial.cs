using Module.ApiClient.Abstractions;
using Module.ApiClient.Serialization;

namespace Module.ApiClient.Generated;

public partial class ModuleApiClient
{
    public static ModuleApiClientOptions ClientOptions { get; set; } = new();

    static partial void UpdateJsonSerializerSettings(System.Text.Json.JsonSerializerOptions settings)
    {
        settings.TypeInfoResolverChain.Insert(0, ApiClientJsonSerializerContext.Default);
    }

    partial void PrepareRequest(HttpClient client, HttpRequestMessage request, string url)
    {
        ClientOptions.ApplyRequest(request);
    }

    partial void ProcessResponse(HttpClient client, HttpResponseMessage response)
    {
        ClientOptions.ApplyResponse(response);
    }
}
