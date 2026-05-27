# Module Part 1: API and C# Client Generation

This solution implements only Part 1 of the provided module.

## Projects

- `Module.Api` is a .NET 8 ASP.NET Core API.
- `Module.ApiClient` is a .NET 8 client library generated from the API OpenAPI document.
- `openapi/module-api.json` is the generated OpenAPI contract used by the client project.

## API Design

The API contains both requested endpoint styles:

- MVC controller with repository-backed CRUD:
  - `GET /api/orders`
  - `GET /api/orders/{id}`
  - `POST /api/orders`
  - `PUT /api/orders/{id}`
  - `PATCH /api/orders/{id}`
  - `DELETE /api/orders/{id}`
- Minimal API order list: `GET /api/minimal/orders`

`OrdersController` depends on `IOrderRepository`, with `InMemoryOrderRepository` providing a seeded dummy order list and add/update/delete behavior.

Swagger/OpenAPI is enabled through `Swashbuckle.AspNetCore`. XML comments are generated and included in the OpenAPI document so generated client methods and DTOs keep useful summaries.

The request and response models include nested classes/records, explicit non-type-default values, generic envelopes, and a long namespace model:

- `GenericEnvelope<T>` wraps class and record payloads.
- `YourCompanyName.Product.Api.Models.Domain.ProductCatalogReference` proves lengthy API namespaces can be flattened by the client generator.
- `ExcludeFromClientGenerationAttribute` and `ExcludeFromClientGenerationSchemaFilter` add an `x-client-exclude` OpenAPI extension for API-only models.
- Endpoints can be excluded from client OpenAPI output via `[ApiExplorerSettings(IgnoreApi = true)]` for controllers or `.ExcludeFromDescription()` for Minimal APIs.

System.Text.Json source generation is configured globally through `ApiJsonSerializerContext` for MVC and Minimal API serialization.

All expected error responses use `ProblemDetails`. Validation failures, explicit bad requests, unhandled exceptions, and status-code pages are normalized to the same strongly typed error template.

## Client Generation

The client uses `NSwag.MSBuild` with `SystemTextJson` output:

- Config: `Module.ApiClient/nswag.json`
- Generated code: `Module.ApiClient/Generated/ModuleApiClient.g.cs`
- Build-time regeneration: `dotnet build Module.ApiClient/Module.ApiClient.csproj`

The generated client injects `HttpClient` and exposes NSwag partial hooks. `Module.ApiClient` adds a small hand-written wrapper for DI, source-generated JSON, request/response hooks, and strongly typed exception propagation:

```csharp
services.AddModuleApiClient(options =>
{
    options.BaseAddress = new Uri("https://localhost:5001/");
    options.BearerToken = "token";
    options.BeforeSend = request => request.Headers.Add("X-Trace", "demo");
    options.AfterReceive = response => Console.WriteLine(response.StatusCode);
});
```

Non-success responses with `ProblemDetails` are translated to `ModuleApiException`, preserving the status code and error details.

## Useful Commands

```powershell
dotnet tool restore
dotnet build Module.slnx
dotnet swagger tofile --output openapi\module-api.json Module.Api\bin\Debug\net8.0\Module.Api.dll v1
dotnet nswag run Module.ApiClient\nswag.json
dotnet run --project Module.Api
```

## API Calls

Endpoint details and curl examples are documented in `API_ENDPOINTS_README.md`.

Import `Module.Api.postman_collection.json` into Postman to call all public endpoints.
