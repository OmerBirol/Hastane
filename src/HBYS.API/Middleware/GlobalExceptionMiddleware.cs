using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace HBYS.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var message = GetUserMessage(exception);
        var statusCode = exception switch
        {
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            InvalidOperationException => HttpStatusCode.BadRequest,
            KeyNotFoundException => HttpStatusCode.NotFound,
            ArgumentException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError
        };
        context.Response.StatusCode = (int)statusCode;
        var body = JsonSerializer.Serialize(new { error = message });
        await context.Response.WriteAsync(body);
    }

    private string GetUserMessage(Exception? ex)
    {
        var msg = ex?.Message ?? "";
        var inner = ex?.InnerException?.Message ?? "";
        if (msg.Contains("ORA-01013", StringComparison.OrdinalIgnoreCase) || inner.Contains("ORA-01013", StringComparison.OrdinalIgnoreCase) ||
            msg.Contains("user requested cancel", StringComparison.OrdinalIgnoreCase))
            return "İşlem zaman aşımına uğradı. Veritabanı yanıt vermedi. Lütfen diğer SQL Developer / uygulama oturumlarını kapatıp tekrar deneyin.";
        if (ex == null) return "Beklenmeyen bir hata oluştu.";
        return ex switch
        {
            UnauthorizedAccessException => ex.Message,
            InvalidOperationException => ex.Message,
            KeyNotFoundException => ex.Message,
            ArgumentException => ex.Message,
            _ => _env.IsDevelopment() ? (ex.Message ?? "Beklenmeyen bir hata oluştu.") : "Beklenmeyen bir hata oluştu."
        };
    }
}
