using Emulator.WebApi;
using Emulator.WebApi.Services;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(
    (context, loggerConfiguration) =>
    {
        loggerConfiguration.WriteTo.Console();

        var rollingInterval = RollingInterval.Day;

        loggerConfiguration.WriteTo.File(
            new RenderedCompactJsonFormatter(),
            "logs/log-.json",
            rollingInterval: rollingInterval
        );

        loggerConfiguration.WriteTo.File("logs/log-.txt", rollingInterval: rollingInterval);
    }
);

builder.Services.AddSingleton<JsonPlaceholder>();
builder.Services.AddSingleton<MyTimeService>();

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

app.MapGet("/", () => "Hello World");

app.MapJsonPlaceholderRoutes();
app.MapExampleQueryDeserialization();
app.MapExampleRequestDelegateHandlers(app.Services);

app.Run();
