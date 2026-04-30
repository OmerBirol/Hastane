using HBYS.Application.DTOs.Audit;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditService(IAuditLogRepository auditLogRepository) => _auditLogRepository = auditLogRepository;

    public async Task LogAsync(string action, string? entityType, string? entityId, string? oldValue, string? newValue, decimal? userId, string? username, string? ipAddress, string? userAgent, CancellationToken cancellationToken = default)
    {
        await _auditLogRepository.InsertAsync(new AuditLog
        {
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            OldValue = oldValue,
            NewValue = newValue,
            UserId = userId,
            Username = username,
            IpAddress = ipAddress,
            UserAgent = userAgent
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetLogsAsync(int skip, int take, string? entityType, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var list = await _auditLogRepository.GetAsync(skip, take, entityType, from, to, cancellationToken);
        return list.Select(x => new AuditLogDto
        {
            Id = x.Id,
            UserId = x.UserId,
            Username = x.Username,
            Action = x.Action,
            EntityType = x.EntityType,
            EntityId = x.EntityId,
            OldValue = x.OldValue,
            NewValue = x.NewValue,
            IpAddress = x.IpAddress,
            CreatedAt = x.CreatedAt
        }).ToList();
    }
}
