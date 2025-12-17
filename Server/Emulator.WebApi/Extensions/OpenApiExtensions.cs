using Microsoft.OpenApi;

namespace Emulator.WebApi.Extensions;

internal static class OpenApiExtensions
{
    public static OpenApiOperation WithRequiredQueryParameter(
        this OpenApiOperation operation,
        string parameterName
    )
    {
        operation.Parameters ??= new List<IOpenApiParameter>();

        operation.Parameters.Add(
            new OpenApiParameter
            {
                Name = parameterName,
                In = ParameterLocation.Query,
                Required = true,
                Schema = new OpenApiSchema { Type = JsonSchemaType.String }
            }
        );

        return operation;
    }
}
