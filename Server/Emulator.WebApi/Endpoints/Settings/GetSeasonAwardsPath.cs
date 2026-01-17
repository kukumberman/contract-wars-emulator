using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint("setting/getSeasonAwardsPath")]
internal sealed class GetSeasonAwardsPath
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("AwardsManager_getSeasonAwardsPath");
        return Results.Json(jsonObject);
    }
}
