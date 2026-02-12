using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.FileProviders;

namespace Emulator.WebApi.Extensions;

public static class ProtectedStaticFileExtensions
{
    public static IApplicationBuilder UseProtectedStaticFiles(
        this WebApplication app,
        StaticFileOptions options,
        PathString listRequestPath
    )
    {
        app.MapWhen(
            context => context.Request.Path.StartsWithSegments(options.RequestPath),
            appBuilder =>
            {
                appBuilder.Use(
                    async (context, next) =>
                    {
                        if (!ProtectedRouteService.IsValid(context))
                        {
                            await Results.Unauthorized().ExecuteAsync(context);
                            return;
                        }

                        await next();
                    }
                );

                appBuilder.UseStaticFiles(options);
            }
        );

        var memoryCache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 1 });

        app.MapGet(
            listRequestPath,
            (HttpRequest request) =>
            {
                var fileProvider = (options.FileProvider as PhysicalFileProvider)!;
                var fileDirectory = fileProvider.Root;

                memoryCache.TryGetValue(fileDirectory, out string[]? files);

                if (files == null)
                {
                    files = Directory.GetFiles(fileDirectory, "*", SearchOption.AllDirectories);

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(10))
                        .SetSize(1);

                    memoryCache.Set(fileDirectory, files, cacheOptions);
                }

                var basePath = app.Environment.WebRootPath;
                var requestBasePath = request.Scheme + Uri.SchemeDelimiter + request.Host;

                var ipAddress = request.HttpContext.Connection.RemoteIpAddress!.MapToIPv4();

                var ip = ipAddress.ToString();

                var dateTimeValidTo = DateTime.UtcNow.AddSeconds(10);
                var validto = new DateTimeOffset(dateTimeValidTo).ToUnixTimeSeconds().ToString();

                var urls = files
                    .Select(x => x.Replace(basePath, requestBasePath).Replace("\\", "/"))
                    .Select(x =>
                        QueryHelpers.AddQueryString(
                            x,
                            ProtectedRouteService.CreateQueryParams(
                                new Uri(x).LocalPath,
                                ip,
                                validto
                            )
                        )
                    )
                    .ToArray();

                return Results.Json(urls);
            }
        );

        return app;
    }
}

public sealed class ProtectedRouteService
{
    public static IReadOnlyDictionary<string, string?> CreateQueryParams(
        string requestPath,
        string ip,
        string validto
    )
    {
        var values = new string[] { requestPath, validto, ip };
        var serverSideHash = CalculateHash(values);

        var queryParams = new Dictionary<string, string?>()
        {
            { "validto", validto },
            { "ip", ip },
            { "hash", serverSideHash }
        };

        return queryParams;
    }

    public static bool IsValid(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress!.MapToIPv4();

        var query = context.Request.Query;

        if (
            !query.TryGetValue("validto", out var queryValidto)
            || !query.TryGetValue("ip", out var queryIp)
            || !query.TryGetValue("hash", out var queryHash)
        )
        {
            return false;
        }

        var validto = queryValidto.ToString();
        var _ = queryIp.ToString();
        var hash = queryHash.ToString();

        var dateTimeValidTo = DateTimeOffset.FromUnixTimeSeconds(int.Parse(validto)).UtcDateTime;

        if (DateTime.UtcNow > dateTimeValidTo)
        {
            return false;
        }

        var requestPath = context.Request.Path.Value!;

        var values = new string[] { requestPath, validto, ipAddress.ToString() };

        var serverSideHash = CalculateHash(values);

        return hash == serverSideHash;
    }

    private static string CalculateHash(IEnumerable<string> values)
    {
        var sb = new StringBuilder();

        foreach (var item in values)
        {
            sb.Append(item);
        }

        var inputBytes = Encoding.UTF8.GetBytes(sb.ToString());

        var outputBytes = MD5.HashData(inputBytes);

        sb.Clear();

        foreach (var item in outputBytes)
        {
            sb.Append(item.ToString("x2"));
        }

        return sb.ToString();
    }
}
