using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IOracleConnectionFactory _factory;

    public UserRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<User?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, username, password_hash AS PasswordHash, email, role_id AS RoleId, is_active AS IsActive, last_login_at AS LastLoginAt, created_at AS CreatedAt, updated_at AS UpdatedAt FROM users WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<User>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, username, password_hash AS PasswordHash, email, role_id AS RoleId, is_active AS IsActive, last_login_at AS LastLoginAt, created_at AS CreatedAt, updated_at AS UpdatedAt FROM users WHERE UPPER(username) = UPPER(:username)";
        return await conn.QueryFirstOrDefaultAsync<User>(new CommandDefinition(sql, new { username }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"SELECT * FROM (SELECT id, username, password_hash AS PasswordHash, email, role_id AS RoleId, is_active AS IsActive, last_login_at AS LastLoginAt, created_at AS CreatedAt, updated_at AS UpdatedAt, ROW_NUMBER() OVER (ORDER BY id) rn FROM users) WHERE rn > :skip AND rn <= :skip + :take";
        var list = await conn.QueryAsync<User>(new CommandDefinition(sql, new { skip, take }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    private const int InsertCommandTimeoutSeconds = 10;

    public async Task<decimal> InsertAsync(User user, CancellationToken cancellationToken = default)
    {
        decimal id;
        using (var connNexval = _factory.CreateConnection())
        {
            id = await connNexval.QuerySingleAsync<decimal>(new CommandDefinition("SELECT seq_users.NEXTVAL AS Id FROM DUAL", cancellationToken: cancellationToken, commandTimeout: 5));
        }
        using (var connInsert = _factory.CreateConnection())
        {
            try
            {
                await connInsert.ExecuteAsync(new CommandDefinition(
                    "SELECT id FROM roles WHERE id = :roleId FOR UPDATE NOWAIT",
                    new { roleId = user.RoleId },
                    cancellationToken: cancellationToken,
                    commandTimeout: 3));
            }
            catch (Exception ex)
            {
                var ora = ex is OracleException o ? o : ex.InnerException as OracleException;
                if (ora?.Number == 54)
                    throw new InvalidOperationException("Seçilen rol şu an başka bir işlem tarafından kullanılıyor. Lütfen birkaç saniye sonra tekrar deneyin.");
                throw;
            }
            const string sql = @"INSERT INTO users (id, username, password_hash, email, role_id, is_active) VALUES (:id, :username, :passwordHash, :email, :roleId, :isActive)";
            await connInsert.ExecuteAsync(new CommandDefinition(sql, new { id, user.Username, passwordHash = user.PasswordHash, user.Email, user.RoleId, isActive = user.IsActive ? 1 : 0 }, cancellationToken: cancellationToken, commandTimeout: InsertCommandTimeoutSeconds));
            if (connInsert is OracleConnection oraConn)
                oraConn.Commit();
        }
        return id;
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "UPDATE users SET email = :email, role_id = :roleId, is_active = :isActive, password_hash = :passwordHash, updated_at = CURRENT_TIMESTAMP WHERE id = :id";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { user.Email, user.RoleId, user.IsActive, user.PasswordHash, user.Id }, cancellationToken: cancellationToken));
    }

    public async Task UpdateLastLoginAsync(decimal userId, DateTime at, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(new CommandDefinition("UPDATE users SET last_login_at = :at WHERE id = :userId", new { at, userId }, cancellationToken: cancellationToken));
    }
}
