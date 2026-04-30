using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Infrastructure.Data;

namespace HBYS.Infrastructure.Repositories;

public class SecretaryDoctorRepository : ISecretaryDoctorRepository
{
    private readonly IOracleConnectionFactory _factory;

    public SecretaryDoctorRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<decimal?> GetDoctorIdBySecretaryUserIdAsync(decimal secretaryUserId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT doctor_id FROM secretary_doctor_assignments WHERE secretary_user_id = :secretaryUserId";
        return await conn.QueryFirstOrDefaultAsync<decimal?>(new CommandDefinition(sql, new { secretaryUserId }, cancellationToken: cancellationToken));
    }

    public async Task SetAssignmentAsync(decimal secretaryUserId, decimal doctorId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"MERGE INTO secretary_doctor_assignments t
USING (SELECT :secretaryUserId AS secretary_user_id, :doctorId AS doctor_id FROM dual) s
ON (t.secretary_user_id = s.secretary_user_id)
WHEN MATCHED THEN UPDATE SET t.doctor_id = s.doctor_id
WHEN NOT MATCHED THEN INSERT (id, secretary_user_id, doctor_id) VALUES (seq_secretary_doctor_assignments.NEXTVAL, s.secretary_user_id, s.doctor_id)";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { secretaryUserId, doctorId }, cancellationToken: cancellationToken));
    }
}
