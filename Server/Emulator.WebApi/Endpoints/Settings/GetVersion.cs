using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint("setting/getVersion")]
internal sealed class GetVersion
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("setting/getVersion");
        return Results.Json(jsonObject);
    }
}
