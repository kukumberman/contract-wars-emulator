using System.Text.Json.Nodes;

internal class JsonPlaceholder
{
    private readonly IHostEnvironment _environment;

    public JsonPlaceholder(IHostEnvironment environment)
    {
        _environment = environment;
    }

    public IResult RespondWithJson(string filename)
    {
        var path = Path.Combine(_environment.ContentRootPath, "json", filename + ".json");

        var json = File.ReadAllText(path);

        var jsonObject = JsonNode.Parse(json);

        return Results.Ok(jsonObject);
    }
}
