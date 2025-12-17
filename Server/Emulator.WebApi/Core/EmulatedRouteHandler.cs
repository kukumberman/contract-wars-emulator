namespace Emulator.WebApi.Core;

internal static class EmulatedRouteHandler
{
    public static Func<HttpContext, Task<IResult>> Create(
        string queryParamName,
        IReadOnlyDictionary<string, RequestDelegate> idToDelegateMap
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

            if (idToDelegateMap.TryGetValue(param, out var requestDelegate))
            {
                await requestDelegate.Invoke(context);

                return Results.Empty;
            }

            return Results.NotFound(
                string.Format(@"Request delegate for action ""{0}"" is not found", param)
            );
        };
    }
}
