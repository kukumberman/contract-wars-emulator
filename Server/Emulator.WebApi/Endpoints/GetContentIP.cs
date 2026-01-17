using System.Text.Json.Nodes;

namespace Emulator.WebApi.Endpoints;

internal sealed class GetContentIP
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("GetContentIP");

        // todo
        //jsonObject["server"] = "localhost:5544";

        return Results.Ok(jsonObject);
    }
}
