using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint("setting/getRoulette")]
internal sealed class GetRoulette
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("setting/getRoulette");
        return Results.Json(jsonObject);
    }
}
