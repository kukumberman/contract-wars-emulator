using System.Reflection;
using System.Text.RegularExpressions;
using Emulator.WebApi.Core.Attributes;

namespace Emulator.WebApi.Core;

internal static class EmulatedRouteHandler
{
    public static Func<HttpContext, Task<IResult>> Create(
        string queryParamName,
        IReadOnlyDictionary<Type, RequestDelegate> typeToDelegateMap
    )
    {
        return async (context) =>
        {
            if (!context.Request.Query.TryGetValue(queryParamName, out var queryParamValues))
            {
                return Results.BadRequest(
                    string.Format(@"Query param ""{0}"" is required", queryParamName)
                );
            }

            var param = queryParamValues.ToString();

            // todo: possible optimization may be introduced for linear loop below

            foreach (var pair in typeToDelegateMap)
            {
                var type = pair.Key;
                var requestDelegate = pair.Value;

                var endpointAttribute = type.GetCustomAttribute<MyEndpointAttribute>();

                if (endpointAttribute == null)
                {
                    throw new Exception();
                }

                if (Match(param, endpointAttribute))
                {
                    await requestDelegate.Invoke(context);

                    return Results.Empty;
                }
            }

            return Results.NotFound(
                string.Format(@"Request delegate for action ""{0}"" is not found", param)
            );
        };
    }

    private static bool Match(string param, MyEndpointAttribute endpointAttribute)
    {
        if (
            param == endpointAttribute.StringParam
            && endpointAttribute.MatchOption == MatchOption.Simple
        )
        {
            return true;
        }

        if (endpointAttribute.MatchOption == MatchOption.Regex)
        {
            var regex = new Regex(endpointAttribute.StringParam);

            return regex.IsMatch(param);
        }

        return false;
    }
}
