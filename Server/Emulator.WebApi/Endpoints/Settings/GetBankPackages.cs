using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint("setting/getBankPackages")]
internal sealed class GetBankPackages
{
    public static async Task<IResult> InvokeAsync(string lang, JsonPlaceholder jsonPlaceholder)
    {
        var path = "setting/getBankPackages" + lang;
        var jsonObject = jsonPlaceholder.Read<JsonObject>(path);
        return Results.Json(jsonObject);
    }
}
