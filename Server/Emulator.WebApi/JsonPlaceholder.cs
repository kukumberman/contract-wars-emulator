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

    public T Read<T>(string filename)
    {
        var path = Path.Combine(_environment.ContentRootPath, "json", filename + ".json");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException();
        }

        var json = File.ReadAllText(path);

        var data = JsonSerializer.Deserialize<T>(json, _jsonOptions);

        return data;
    }

    public IResult RespondWithJson(string filename)
    {
        return Results.Ok(Read<JsonNode>(filename));
    }
}
