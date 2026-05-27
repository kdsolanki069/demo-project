using System.Net.Http.Headers;

namespace Module.ApiClient.Abstractions;

public sealed class ModuleApiClientOptions
{
    public Uri? BaseAddress { get; set; }

    public string? BearerToken { get; set; }

    public Action<HttpRequestMessage>? BeforeSend { get; set; }

    public Action<HttpResponseMessage>? AfterReceive { get; set; }

    internal void ApplyRequest(HttpRequestMessage request)
    {
        if (!string.IsNullOrWhiteSpace(BearerToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);
        }

        BeforeSend?.Invoke(request);
    }

    internal void ApplyResponse(HttpResponseMessage response)
    {
        AfterReceive?.Invoke(response);
    }
}
