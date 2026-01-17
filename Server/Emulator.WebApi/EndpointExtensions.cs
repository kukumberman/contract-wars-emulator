using Emulator.WebApi.Core;
using Emulator.WebApi.Endpoints;
using Emulator.WebApi.Endpoints.Clans;
using Emulator.WebApi.Endpoints.Customization;
using Emulator.WebApi.Endpoints.Settings;
using Emulator.WebApi.Endpoints.User;
using Emulator.WebApi.Extensions;

namespace Emulator.WebApi;

internal static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapEmulatedEndpoints(
        this IEndpointRouteBuilder endpoints,
        IServiceProvider serviceProvider
    )
    {
        var requestDelegateFactoryOptions = new RequestDelegateFactoryOptions()
        {
            ThrowOnBadRequest = true,
            ServiceProvider = serviceProvider,
        };

        var builder = new RequestDelegateBuilder(requestDelegateFactoryOptions);

        endpoints.MapPost(
            "/getcontentinfo.php",
            builder.CreateRequestDelegate(typeof(GetContentIP))
        );

        endpoints
            .MapGet(
                "/adm.php",
                builder.CreateCallback(
                    "q",
                    new Type[]
                    {
                        typeof(GetAchievements),
                        typeof(GetBankPackages),
                        typeof(GetBoxes),
                        typeof(GetClanSkills),
                        typeof(GetGlobals),
                        typeof(GetHints),
                        typeof(GetMaps),
                        typeof(GetRoulette),
                        typeof(GetSkills),
                        typeof(GetTask),
                        typeof(GetVersion),
                        typeof(GetWeapons),
                    }
                )
            )
            .AddOpenApiOperationTransformer(
                (operation, context, ct) =>
                {
                    operation.WithRequiredQueryParameter("q");

                    return Task.CompletedTask;
                }
            );

        endpoints
            .MapPost(
                "/adm.php",
                builder.CreateCallback(
                    "q",
                    new Type[]
                    {
                        //
                        typeof(GetAwards),
                        typeof(GetSeasonAwardsPath),
                        typeof(LoadMasteringInfo),
                        typeof(MasteringMainLoad),
                        typeof(MasteringSaveSuits),
                    }
                )
            )
            .AddOpenApiOperationTransformer(
                (operation, context, ct) =>
                {
                    operation.WithRequiredQueryParameter("q");

                    return Task.CompletedTask;
                }
            );

        endpoints
            .MapPost(
                "/",
                builder.CreateCallback(
                    "action",
                    new Type[]
                    {
                        //
                        typeof(InitUser),
                        typeof(PassFriendList),
                        typeof(LoadProfile),
                        typeof(GetAttempts),
                        typeof(StandaloneKeepaliveRequest),
                        typeof(RouletteGetPrize),
                        typeof(BankGUI_get_transactions),
                        typeof(SaveProfile),
                        typeof(CWSABuyRequest),
                        typeof(CWSAUpdateBalanceRequest),
                        typeof(LoadRating),
                        typeof(CarrierGUI_LoadInfo),
                        typeof(HttpMasterServer_RequestHostList),
                        typeof(CarrierGUI_CarrierOverall),
                        typeof(UnlockWeapon_cr),
                        typeof(UnlockWeapon_gp),
                        typeof(ActivatePromo),
                    }
                )
            )
            .AddOpenApiOperationTransformer(
                (operation, context, ct) =>
                {
                    operation.WithRequiredQueryParameter("action");

                    return Task.CompletedTask;
                }
            );

        endpoints
            .MapPost(
                "/clans.php",
                builder.CreateCallback(
                    "action",
                    new Type[]
                    { //
                        typeof(ListClan),
                        typeof(LoadDetailInfo),
                        typeof(SendRequest),
                    }
                )
            )
            .AddOpenApiOperationTransformer(
                (operation, context, ct) =>
                {
                    operation.WithRequiredQueryParameter("action");

                    return Task.CompletedTask;
                }
            );

        return endpoints;
    }
}
