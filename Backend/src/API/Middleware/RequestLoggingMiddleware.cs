using System.Diagnostics;

namespace API.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;
        var ip = context.Connection.RemoteIpAddress?.ToString();

        try
        {
            await _next(context);
            sw.Stop();

            var statusCode = context.Response.StatusCode;
            var level = statusCode >= 500 ? LogLevel.Error :
                        statusCode >= 400 ? LogLevel.Warning :
                        LogLevel.Information;

            _logger.Log(level, "{Method} {Path} responded {StatusCode} in {ElapsedMs}ms (IP: {IP}, User: {User})",
                method, path, statusCode, sw.ElapsedMilliseconds, ip,
                context.User?.Identity?.Name ?? "anonymous");
        }
        catch (Exception)
        {
            sw.Stop();
            _logger.LogError("{Method} {Path} failed after {ElapsedMs}ms (IP: {IP})",
                method, path, sw.ElapsedMilliseconds, ip);
            throw;
        }
    }
}