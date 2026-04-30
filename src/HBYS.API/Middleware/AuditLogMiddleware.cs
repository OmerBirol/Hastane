using System.Security.Claims;
using HBYS.Application.Interfaces;

namespace HBYS.API.Middleware;

public class AuditLogMiddleware
{
    private readonly RequestDelegate _next;

    public AuditLogMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IAuditService auditService)
    {
        await _next(context);
        if (context.Request.Method != "GET" && context.Response.StatusCode is >= 200 and < 300)
        {
            try
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var username = context.User.FindFirst(ClaimTypes.Name)?.Value;
                decimal? userId = decimal.TryParse(userIdClaim, out var uid) ? uid : null;
                var path = context.Request.Path.Value ?? "";
                var action = $"{context.Request.Method} {path}";
                var ip = context.Connection.RemoteIpAddress?.ToString();
                var userAgent = context.Request.Headers.UserAgent.FirstOrDefault();
                await auditService.LogAsync("API_ACCESS", "Request", path, null, action, userId, username, ip, userAgent);
            }
            catch
            {
                // Audit failure should not break the request
            }
        }
    }
}
