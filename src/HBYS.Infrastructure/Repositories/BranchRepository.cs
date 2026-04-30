using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;

namespace HBYS.Infrastructure.Repositories;

public class BranchRepository : IBranchRepository
{
    private readonly IOracleConnectionFactory _factory;

    public BranchRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<Branch?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, name, code, description, is_active AS IsActive, created_at AS CreatedAt FROM branches WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<Branch>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Branch>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        var sql = "SELECT id, name, code, description, is_active AS IsActive, created_at AS CreatedAt FROM branches" + (activeOnly ? " WHERE is_active = 1" : "") + " ORDER BY name";
        var list = await conn.QueryAsync<Branch>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }
}
