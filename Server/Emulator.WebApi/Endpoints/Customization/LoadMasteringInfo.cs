using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Customization;

[MyEndpoint("customization/player/load")]
internal sealed class LoadMasteringInfo
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("LoadMasteringInfo");

        return Results.Ok(jsonObject);
    }
}
