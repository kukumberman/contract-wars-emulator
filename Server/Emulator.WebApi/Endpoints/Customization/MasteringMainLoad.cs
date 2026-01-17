using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Customization;

[MyEndpoint("customization/player/main_load")]
internal sealed class MasteringMainLoad
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("MasteringMainLoad");

        return Results.Ok(jsonObject);
    }
}
