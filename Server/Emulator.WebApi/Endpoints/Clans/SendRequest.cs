using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Clans;

[MyEndpoint("send_request")]
internal sealed class SendRequest
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("SendRequest");

        return Results.Ok(jsonObject);
    }
}
