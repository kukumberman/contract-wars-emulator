using System.Diagnostics;
using Microsoft.AspNetCore.Http.Extensions;

namespace Emulator.WebApi
{
    [Obsolete]
    public sealed class CustomRequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        public CustomRequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<CustomRequestLoggingMiddleware> logger
        )
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;

            var url = string.Concat(
                [request.PathBase.Value, request.Path.Value, request.QueryString.Value]
            );

            var startTime = DateTime.UtcNow;
            var stopwatch = Stopwatch.StartNew();

            var statusCode = 0;

            try
            {
                await _next(context);

                statusCode = context.Response.StatusCode;
            }
            catch (Exception ex)
            {
                if (ex is BadHttpRequestException badHttpRequestException)
                {
                    statusCode = badHttpRequestException.StatusCode;
                }
                else
                {
                    statusCode = StatusCodes.Status500InternalServerError;
                }

                throw;
            }
            finally
            {
                stopwatch.Stop();

                var ms = (int)stopwatch.Elapsed.TotalMilliseconds;

                _logger.LogInformation(
                    "{Method} {Url} {Protocol} {StatusCode} ({Elapsed} ms)",
                    request.Method,
                    request.GetDisplayUrl(),
                    request.Protocol,
                    statusCode,
                    ms
                );
            }
        }
    }
}
