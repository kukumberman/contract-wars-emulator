using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint("setting/getMaps")]
internal sealed class GetMaps
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("setting/getMaps");
        return Results.Json(jsonObject);
    }
}
