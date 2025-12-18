using SerilogDemo.Domain.Interfaces;
using System.Diagnostics;
using System.Text;

namespace SerilogDemo.API.Middleware;

/// <summary>
/// Middleware to automatically log all incoming HTTP requests.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAppLogger _logger;

    public RequestLoggingMiddleware(RequestDelegate next, IAppLogger logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];

        try
        {
         //   await LogRequest(context, requestId);
            await _next(context);
          //  stopwatch.Stop();

            //_logger.LogReceivedRequest(
            //    $"Request completed - {context.Request.Method} {context.Request.Path}",
            //    nameof(RequestLoggingMiddleware),
            //    new
            //    {
            //        RequestId = requestId,
            //        StatusCode = context.Response.StatusCode,
            //        DurationMs = stopwatch.ElapsedMilliseconds
            //    });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogException(
                $"Request failed - {context.Request.Method} {context.Request.Path}",
                nameof(RequestLoggingMiddleware),
                ex,
                new { RequestId = requestId, DurationMs = stopwatch.ElapsedMilliseconds });
            throw;
        }
    }

    private async Task LogRequest(HttpContext context, string requestId)
    {
        var request = context.Request;
        string? requestBody = null;

        if (request.ContentLength > 0 && request.ContentLength < 10240)
        {
            request.EnableBuffering();
            using var reader = new StreamReader(request.Body, Encoding.UTF8, false, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        var headers = request.Headers
            .Where(h => !h.Key.StartsWith("Authorization", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(h => h.Key, h => h.Value.ToString());

        _logger.LogReceivedRequest(
            $"Request received - {request.Method} {request.Path}{request.QueryString}",
            nameof(RequestLoggingMiddleware),
            new
            {
                RequestId = requestId,
                Method = request.Method,
                Path = request.Path.Value,
                QueryString = request.QueryString.Value,
                ContentType = request.ContentType,
                Headers = headers,
                Body = requestBody,
                ClientIP = context.Connection.RemoteIpAddress?.ToString()
            });
    }
}

public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}
