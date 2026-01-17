using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Customization;

[MyEndpoint(Pattern, MatchOption.Regex)]
internal sealed class MasteringSaveSuits
{
    private const string Pattern = @"^customization/player/save_suits/(\d+)/(\d+)$";

    private static readonly Regex s_Regex = new Regex(Pattern);

    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("MasteringSaveSuits");

        return Results.Ok(jsonObject);
    }
}
