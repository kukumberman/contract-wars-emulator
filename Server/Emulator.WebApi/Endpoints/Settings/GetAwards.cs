using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint("setting/getAwards")]
internal sealed class GetAwards
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonArray = jsonPlaceholder.Read<JsonArray>("AwardsManager_getAwards");
        return Results.Json(jsonArray);
    }
}
