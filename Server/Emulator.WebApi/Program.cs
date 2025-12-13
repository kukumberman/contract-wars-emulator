using Emulator.WebApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<JsonPlaceholder>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.Use(
    async (context, next) =>
    {
        var request = context.Request;
        var fullUrl = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";

        await next(context);

        Console.WriteLine($"{context.Response.StatusCode} {request.Method} {fullUrl}");
    }
);

app.MapGet("/", () => "Hello World");

app.MapJsonPlaceholderRoutes();

app.Run();
