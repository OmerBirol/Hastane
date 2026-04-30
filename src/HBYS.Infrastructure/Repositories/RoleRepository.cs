using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;

namespace HBYS.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly IOracleConnectionFactory _factory;

    public RoleRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<Role?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, name, description, created_at AS CreatedAt FROM roles WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<Role>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id AS Id, name AS Name, description AS Description, created_at AS CreatedAt FROM roles WHERE UPPER(TRIM(name)) = UPPER(TRIM(:name))";
        return await conn.QueryFirstOrDefaultAsync<Role>(new CommandDefinition(sql, new { name = name.Trim() }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id AS Id, name AS Name, description AS Description, created_at AS CreatedAt FROM roles ORDER BY id";
        var list = await conn.QueryAsync<Role>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }

    /// <summary>Veznedar rolü yoksa mevcut şemaya (API'nin bağlı olduğu kullanıcıya) ekler.</summary>
    public async Task InsertVeznedarIfNotExistsAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"INSERT INTO roles (id, name, description)
            SELECT seq_roles.NEXTVAL, 'Veznedar', 'Vezne/giriş personeli - randevu oluşturma, randevu ve hasta listesi görüntüleme'
            FROM DUAL
            WHERE NOT EXISTS (SELECT 1 FROM roles WHERE UPPER(TRIM(name)) = 'VEZNEDAR')";
        await conn.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }
}
