using Microsoft.AspNetCore.Http;
using System.Net;

namespace Flogut_Main_Panel.Middleware;

public class BearerAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BearerAuthMiddleware> _logger;

    public BearerAuthMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<BearerAuthMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.Contains("/health") || path.Contains("/swagger") || path.Contains("/openapi"))
        {
            await _next(context);
            return;
        }

        if (path.StartsWith("/api/proxy-nodes"))
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("Unauthorized: Missing or invalid Authorization header");
                return;
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();
            var expectedToken = _configuration["SUPER_SECRET_PASSWORD"];

            if (string.IsNullOrEmpty(expectedToken) || token != expectedToken)
            {
                _logger.LogWarning("Unauthorized access attempt with token: {Token}", token);
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("Unauthorized: Invalid token");
                return;
            }
        }

        await _next(context);
    }
}


