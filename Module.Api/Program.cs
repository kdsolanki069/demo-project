using Module.Api.Models.Responses;
using Module.Api.OpenApi;
using Module.Api.Repositories;
using Module.Api.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, ApiJsonSerializerContext.Default);
});

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, ApiJsonSerializerContext.Default);
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problemDetailsFactory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problemDetails = problemDetailsFactory.CreateValidationProblemDetails(
            context.HttpContext,
            context.ModelState,
            StatusCodes.Status400BadRequest,
            "Request validation failed");

        return new BadRequestObjectResult(problemDetails);
    };
});

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Module API",
        Version = "v1",
        Description = "Part 1 API for OpenAPI and C# client generation."
    });
    options.SupportNonNullableReferenceTypes();
    options.SchemaFilter<ExcludeFromClientGenerationSchemaFilter>();

    var xmlPath = Path.Combine(AppContext.BaseDirectory, "Module.Api.xml");
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var problem = new ProblemDetails
        {
            Title = "Unexpected server error",
            Detail = app.Environment.IsDevelopment() ? exception?.Message : "An unexpected error occurred.",
            Status = StatusCodes.Status500InternalServerError,
            Type = "https://httpstatuses.com/500"
        };

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(problem, ApiJsonSerializerContext.Default.ProblemDetails);
    });
});

app.UseStatusCodePages(async statusCodeContext =>
{
    var response = statusCodeContext.HttpContext.Response;
    if (response.HasStarted || response.StatusCode < 400)
    {
        return;
    }

    var problem = new ProblemDetails
    {
        Title = "Request failed",
        Status = response.StatusCode,
        Type = $"https://httpstatuses.com/{response.StatusCode}"
    };

    await response.WriteAsJsonAsync(problem, ApiJsonSerializerContext.Default.ProblemDetails);
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/minimal/orders", (IOrderRepository orderRepository) =>
{
    return Results.Ok(orderRepository.GetAll());
})
.WithName("GetOrdersMinimal")
.WithSummary("Gets all orders from the Minimal API endpoint.")
.WithDescription("Minimal API endpoint that returns the same repository-backed dummy order list as the controller.")
.Produces<IReadOnlyCollection<OrderResponse>>()
.Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);



app.MapGet("/internal/ping", () => Results.Ok(new { status = "ok" }))
    .ExcludeFromDescription();

app.Run();
