using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly IOracleConnectionFactory _factory;

    public AuditLogRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task InsertAsync(AuditLog log, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO audit_logs (id, user_id, username, action, entity_type, entity_id, old_value, new_value, ip_address, user_agent)
            VALUES (seq_audit_logs.NEXTVAL, :userId, :username, :action, :entityType, :entityId, :oldVal, :newVal, :ipAddress, :userAgent) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("userId", log.UserId.HasValue ? (object)log.UserId.Value : DBNull.Value);
        cmd.Parameters.Add("username", log.Username ?? (object)DBNull.Value);
        cmd.Parameters.Add("action", log.Action);
        cmd.Parameters.Add("entityType", log.EntityType ?? (object)DBNull.Value);
        cmd.Parameters.Add("entityId", log.EntityId ?? (object)DBNull.Value);
        cmd.Parameters.Add("oldVal", log.OldValue ?? (object)DBNull.Value);
        cmd.Parameters.Add("newVal", log.NewValue ?? (object)DBNull.Value);
        cmd.Parameters.Add("ipAddress", log.IpAddress ?? (object)DBNull.Value);
        cmd.Parameters.Add("userAgent", log.UserAgent ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLog>> GetAsync(int skip, int take, string? entityType, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"SELECT * FROM (
            SELECT id, user_id AS UserId, username, action, entity_type AS EntityType, entity_id AS EntityId, old_value AS OldValue, new_value AS NewValue, ip_address AS IpAddress, user_agent AS UserAgent, created_at AS CreatedAt,
            ROW_NUMBER() OVER (ORDER BY created_at DESC) rn FROM audit_logs
            WHERE (:entityType IS NULL OR entity_type = :entityType) AND (:fromDate IS NULL OR created_at >= :fromDate) AND (:toDate IS NULL OR created_at <= :toDate)
        ) WHERE rn > :skip AND rn <= :skip + :take";
        var list = await conn.QueryAsync<AuditLog>(new CommandDefinition(sql, new { entityType, fromDate = from, toDate = to, skip, take }, cancellationToken: cancellationToken));
        return list.ToList();
    }
}
