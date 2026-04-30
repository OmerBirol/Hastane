using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly IOracleConnectionFactory _factory;

    public DoctorRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<Doctor?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, user_id AS UserId, branch_id AS BranchId, title, first_name AS FirstName, last_name AS LastName, identity_number AS IdentityNumber, phone, created_at AS CreatedAt, updated_at AS UpdatedAt FROM doctors WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<Doctor>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<Doctor?> GetByUserIdAsync(decimal userId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, user_id AS UserId, branch_id AS BranchId, title, first_name AS FirstName, last_name AS LastName, identity_number AS IdentityNumber, phone, created_at AS CreatedAt, updated_at AS UpdatedAt FROM doctors WHERE user_id = :userId";
        return await conn.QueryFirstOrDefaultAsync<Doctor>(new CommandDefinition(sql, new { userId }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Doctor>> GetByBranchAsync(decimal branchId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, user_id AS UserId, branch_id AS BranchId, title, first_name AS FirstName, last_name AS LastName, identity_number AS IdentityNumber, phone, created_at AS CreatedAt, updated_at AS UpdatedAt FROM doctors WHERE branch_id = :branchId ORDER BY last_name, first_name";
        var list = await conn.QueryAsync<Doctor>(new CommandDefinition(sql, new { branchId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<Doctor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, user_id AS UserId, branch_id AS BranchId, title, first_name AS FirstName, last_name AS LastName, identity_number AS IdentityNumber, phone, created_at AS CreatedAt, updated_at AS UpdatedAt FROM doctors ORDER BY last_name, first_name";
        var list = await conn.QueryAsync<Doctor>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<decimal> InsertAsync(Doctor doctor, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync(cancellationToken);
        const string sql = @"INSERT INTO doctors (id, user_id, branch_id, title, first_name, last_name, phone)
            VALUES (seq_doctors.NEXTVAL, :userId, :branchId, :title, :firstName, :lastName, :phone) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("userId", doctor.UserId);
        cmd.Parameters.Add("branchId", doctor.BranchId);
        cmd.Parameters.Add("title", doctor.Title ?? (object)DBNull.Value);
        cmd.Parameters.Add("firstName", doctor.FirstName);
        cmd.Parameters.Add("lastName", doctor.LastName);
        cmd.Parameters.Add("phone", doctor.Phone ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }
}
