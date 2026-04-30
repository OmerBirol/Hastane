namespace HBYS.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(string action, string? entityType, string? entityId, string? oldValue, string? newValue, decimal? userId, string? username, string? ipAddress, string? userAgent, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HBYS.Application.DTOs.Audit.AuditLogDto>> GetLogsAsync(int skip, int take, string? entityType, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
}
