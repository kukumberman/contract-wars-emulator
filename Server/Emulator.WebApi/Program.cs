using Emulator.WebApi;
using Emulator.WebApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<JsonPlaceholder>();
builder.Services.AddSingleton<MyTimeService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseMiddleware<CustomRequestLoggingMiddleware>();

app.MapGet("/", () => "Hello World");

app.MapJsonPlaceholderRoutes();
app.MapExampleQueryDeserialization();
app.MapExampleRequestDelegateHandlers(app.Services);

app.Run();
