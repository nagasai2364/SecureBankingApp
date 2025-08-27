using System.Security.Claims;
using SecureBankingApp.Core.Entities;
using SecureBankingApp.Core.Interfaces;

namespace SecureBankingApp.API.Middleware;

public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IAuditLogRepository auditLogRepository)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            await _next(context);
        }
        finally
        {
            var endTime = DateTime.UtcNow;
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            var path = context.Request.Path;
            var method = context.Request.Method;
            var statusCode = context.Response.StatusCode;

            // Only log authenticated requests to API endpoints
            if (userId != null && path.StartsWithSegments("/api"))
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Action = $"{method} {path}",
                    Resource = path,
                    IpAddress = ipAddress,
                    Timestamp = startTime,
                    Details = $"Status: {statusCode}, Duration: {(endTime - startTime).TotalMilliseconds}ms"
                };

                try
                {
                    await auditLogRepository.AddAsync(auditLog);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to write audit log");
                }
            }
        }
    }
}
