using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IAuditLogRepository
{
    Task InsertAsync(AuditLog log, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> GetAsync(int skip, int take, string? entityType, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
}
