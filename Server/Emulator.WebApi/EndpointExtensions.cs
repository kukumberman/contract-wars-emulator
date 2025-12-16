namespace Emulator.WebApi;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapJsonPlaceholderRoutes(
        this IEndpointRouteBuilder endpoints
    )
    {
        endpoints.MapPost(
            "/",
            (HttpContext context, JsonPlaceholder jsonPlaceholder) =>
            {
                if (context.Request.Query.TryGetValue("action", out var action))
                {
                    if (Data.mapAction.TryGetValue(action.ToString(), out var filename))
                    {
                        return jsonPlaceholder.RespondWithJson(filename);
                    }
                }

                return Results.NotFound();
            }
        );

        // getcontentinfo.php?&expire=1672689954&sig=b3e74cb70be6bc4a936c55d2fe7c36ef
        endpoints.MapPost(
            "/getcontentinfo.php",
            (JsonPlaceholder jsonPlaceholder) => jsonPlaceholder.RespondWithJson("GetContentIP")
        );

        endpoints.MapGet(
            "/adm.php",
            (HttpContext context, JsonPlaceholder jsonPlaceholder) =>
            {
                if (context.Request.Query.TryGetValue("q", out var q))
                {
                    if (Data.mapGetQ.TryGetValue(q.ToString(), out var filename))
                    {
                        return jsonPlaceholder.RespondWithJson(filename);
                    }
                }

                return Results.NotFound();
            }
        );

        endpoints.MapPost(
            "/adm.php",
            (HttpContext context, JsonPlaceholder jsonPlaceholder) =>
            {
                if (context.Request.Query.TryGetValue("q", out var q))
                {
                    if (Data.mapPostQ.TryGetValue(q.ToString(), out var filename))
                    {
                        return jsonPlaceholder.RespondWithJson(filename);
                    }
                }

                return Results.NotFound();
            }
        );

        endpoints.MapPost(
            "/clans.php",
            (HttpContext context, JsonPlaceholder jsonPlaceholder) =>
            {
                if (context.Request.Query.TryGetValue("action", out var action))
                {
                    if (Data.mapPostClans.TryGetValue(action.ToString(), out var filename))
                    {
                        return jsonPlaceholder.RespondWithJson(filename);
                    }
                }

                return Results.NotFound();
            }
        );

        return endpoints;
    }

    public static IEndpointRouteBuilder MapExampleQueryDeserialization(
        this IEndpointRouteBuilder endpoints
    )
    {
        endpoints.MapGet(
            "/ExampleQueryDeserialization-1",
            ([AsParameters] ExampleParameters args) => Results.Ok(args)
        );

        endpoints.MapGet(
            "/ExampleQueryDeserialization-2",
            (HttpContext context) =>
            {
                var instance = context.Request.Query.DeserializeObject(typeof(ExampleParameters));
                return Results.Ok(instance);
            }
        );

        return endpoints;
    }
}

public sealed class ExampleParameters
{
    public int Id { get; set; }
    public required string Name { get; set; }
}
