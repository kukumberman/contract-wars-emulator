using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Clans;

[MyEndpoint("list_clans")]
internal sealed class ListClan
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("ListClan");

        return Results.Ok(jsonObject);
    }
}
