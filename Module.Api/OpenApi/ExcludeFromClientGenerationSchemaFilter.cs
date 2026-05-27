using Module.Api.Models;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Module.Api.OpenApi;

public sealed class ExcludeFromClientGenerationSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type.GetCustomAttributes(typeof(ExcludeFromClientGenerationAttribute), inherit: true).Length == 0)
        {
            return;
        }

        schema.Extensions["x-client-exclude"] = new Microsoft.OpenApi.Any.OpenApiBoolean(true);
    }
}
