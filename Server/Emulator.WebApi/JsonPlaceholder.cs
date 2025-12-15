using System.Text.Json;
using System.Text.Json.Nodes;

internal class JsonPlaceholder
{
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions()
    {
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    private readonly IHostEnvironment _environment;

    public JsonPlaceholder(IHostEnvironment environment)
    {
        _environment = environment;
    }

    public IResult RespondWithJson(string filename)
    {
        var path = Path.Combine(_environment.ContentRootPath, "json", filename + ".json");

        var json = File.ReadAllText(path);

        var jsonObject = JsonSerializer.Deserialize<JsonObject>(json, _jsonOptions);

        return Results.Ok(jsonObject);
    }
}
