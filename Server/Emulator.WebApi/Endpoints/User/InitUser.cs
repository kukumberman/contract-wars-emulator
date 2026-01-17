using System.Text.Json.Nodes;
using Emulator.WebApi.Core.Attributes;
using Emulator.WebApi.Services;
using Emulator.WebApi.Utils;

namespace Emulator.WebApi.Endpoints.User;

[MyEndpoint("init")]
internal sealed class InitUser
{
    public static async Task<IResult> InvokeAsync(
        JsonPlaceholder jsonPlaceholder,
        MyTimeService timeService
    )
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("InitUser");

        jsonObject["time"] = timeService.GetNowTimestamp().ToString();

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("recordfriends")]
internal sealed class PassFriendList
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("PassFriendList");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("load")]
internal sealed class LoadProfile
{
    public static async Task<IResult> InvokeAsync(
        JsonPlaceholder jsonPlaceholder,
        MyTimeService timeService
    )
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("LoadProfile");

        // todo
        // value of 24 is defined in globals["contractsTimer"]
        // which means that user have 24 hours to complete contracts or progress will reset
        // this value is not used on client
        // for placeholder: add extra 30 seconds to trigger this request again after time is elapsed

        const int SECONDS_IN_ONE_DAY = 24 * 60 * 60;

        var now = timeService.GetNowTimestamp();
        var todayStartedAt = TimeUtility.FloorTimestampSeconds(now, SECONDS_IN_ONE_DAY);
        var tomorrowStartsAt = todayStartedAt + SECONDS_IN_ONE_DAY;

        jsonObject["data"]["contracts"]["timer_end"] = tomorrowStartsAt;

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("getAttempts")]
internal sealed class GetAttempts
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("GetAttempts");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("keepalive")]
internal sealed class StandaloneKeepaliveRequest
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("StandaloneKeepaliveRequest");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("spinRoulette")]
internal sealed class RouletteGetPrize
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("RouletteGetPrize");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("get_transactions")]
internal sealed class BankGUI_get_transactions
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("BankGUI_get_transactions");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("save")]
internal sealed class SaveProfile
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("SaveProfile");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("buyGP")]
internal sealed class CWSABuyRequest
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("CWSABuyRequest_gp");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("getBalance")]
internal sealed class CWSAUpdateBalanceRequest
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("CWSAUpdateBalanceRequest");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("getrating")]
internal sealed class LoadRating
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("LoadRating");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("overview")]
internal sealed class CarrierGUI_LoadInfo
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("CarrierGUI_LoadInfo");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("gethosts")]
internal sealed class HttpMasterServer_RequestHostList
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("HttpMasterServer_RequestHostList");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("profileLink")]
internal sealed class CarrierGUI_CarrierOverall
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("CarrierGUI_CarrierOverall");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("weaponUnlock")]
internal sealed class UnlockWeapon_cr
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("UnlockWeapon_cr");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("premiumWeaponUnlock")]
internal sealed class UnlockWeapon_gp
{
    public static async Task<IResult> InvokeAsync(JsonPlaceholder jsonPlaceholder)
    {
        var jsonObject = jsonPlaceholder.Read<JsonObject>("UnlockWeapon_gp");

        return Results.Ok(jsonObject);
    }
}

[MyEndpoint("promo")]
internal sealed class ActivatePromo
{
    public static async Task<IResult> InvokeAsync(
        string code,
        ILogger<ActivatePromo> logger,
        JsonPlaceholder jsonPlaceholder
    )
    {
        logger.LogInformation("{code}", code);

        var jsonObject = jsonPlaceholder.Read<JsonObject>("ActivatePromo");

        return Results.Ok(jsonObject);
    }
}
