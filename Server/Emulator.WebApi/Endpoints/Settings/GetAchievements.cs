using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Endpoints.Settings;

[MyEndpoint(Pattern, MatchOption.Regex)]
internal sealed class GetAchievements
{
    private const string Pattern = @"^setting/getAchievements(Ru|En)$";

    private static readonly Regex s_Regex = new Regex(Pattern);

    public static async Task<IResult> InvokeAsync(string q, JsonPlaceholder jsonPlaceholder)
    {
        var match = s_Regex.Match(q);
        var jsonObject = jsonPlaceholder.Read<JsonObject>(match.Value);
        return Results.Json(jsonObject);
    }
}
