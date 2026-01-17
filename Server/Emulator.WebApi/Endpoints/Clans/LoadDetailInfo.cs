using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Clans;

[MyEndpoint("clan_info")]
internal sealed class LoadDetailInfo
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("LoadDetailInfo");

        return Results.Ok(jsonObject);
    }
}
