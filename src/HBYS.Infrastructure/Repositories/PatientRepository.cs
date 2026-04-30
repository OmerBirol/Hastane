using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly IOracleConnectionFactory _factory;

    public PatientRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<Patient?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"SELECT id, identity_number AS IdentityNumber, first_name AS FirstName, last_name AS LastName, birth_date AS BirthDate, gender, phone, email, address, blood_type AS BloodType, created_at AS CreatedAt, updated_at AS UpdatedAt FROM patients WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<Patient>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<bool> HasAppointmentWithDoctorAsync(decimal patientId, decimal doctorId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT COUNT(1) FROM appointments WHERE patient_id = :patientId AND doctor_id = :doctorId";
        var raw = await conn.ExecuteScalarAsync<object>(new CommandDefinition(sql, new { patientId, doctorId }, cancellationToken: cancellationToken));
        var n = raw == null || raw == DBNull.Value ? 0 : Convert.ToDecimal(raw);
        return n > 0;
    }

    public async Task<Patient?> GetByIdentityNumberAsync(string identityNumber, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, identity_number AS IdentityNumber, first_name AS FirstName, last_name AS LastName, birth_date AS BirthDate, gender, phone, email, address, blood_type AS BloodType, created_at AS CreatedAt, updated_at AS UpdatedAt FROM patients WHERE identity_number = :identityNumber";
        return await conn.QueryFirstOrDefaultAsync<Patient>(new CommandDefinition(sql, new { identityNumber }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Patient>> SearchAsync(string? search, int skip, int take, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        var likePattern = string.IsNullOrWhiteSpace(search) ? "%" : "%" + search.Trim() + "%";
        const string sql = @"SELECT * FROM (
            SELECT id, identity_number AS IdentityNumber, first_name AS FirstName, last_name AS LastName, birth_date AS BirthDate, gender, phone, email, address, blood_type AS BloodType, created_at AS CreatedAt, updated_at AS UpdatedAt,
            ROW_NUMBER() OVER (ORDER BY last_name, first_name) rn
            FROM patients
            WHERE (:searchVal = '%' OR UPPER(first_name) LIKE UPPER(:likePattern) OR UPPER(last_name) LIKE UPPER(:likePattern) OR identity_number LIKE :likePattern)
        ) WHERE rn > :skipRows AND rn <= :skipRows + :takeRows";
        var list = await conn.QueryAsync<Patient>(new CommandDefinition(sql, new { searchVal = likePattern, likePattern, skipRows = skip, takeRows = take }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<Patient>> SearchByDoctorAsync(decimal doctorId, string? search, int skip, int take, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        var likePattern = string.IsNullOrWhiteSpace(search) ? "%" : "%" + search.Trim() + "%";
        const string sql = @"SELECT * FROM (
            SELECT pp.id AS id, pp.identity_number AS IdentityNumber, pp.first_name AS FirstName, pp.last_name AS LastName,
                pp.birth_date AS BirthDate, pp.gender, pp.phone, pp.email, pp.address, pp.blood_type AS BloodType,
                pp.created_at AS CreatedAt, pp.updated_at AS UpdatedAt,
                ROW_NUMBER() OVER (ORDER BY pp.last_name, pp.first_name) rn
            FROM (
                SELECT DISTINCT p.id FROM patients p
                INNER JOIN appointments a ON a.patient_id = p.id AND a.doctor_id = :doctorId
                WHERE (:searchVal = '%' OR UPPER(p.first_name) LIKE UPPER(:likePattern) OR UPPER(p.last_name) LIKE UPPER(:likePattern) OR p.identity_number LIKE :likePattern)
            ) x
            INNER JOIN patients pp ON pp.id = x.id
        ) WHERE rn > :skipRows AND rn <= :skipRows + :takeRows";
        var list = await conn.QueryAsync<Patient>(new CommandDefinition(sql, new { doctorId, searchVal = likePattern, likePattern, skipRows = skip, takeRows = take }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<Patient>> GetByDoctorIdAsync(decimal doctorId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"SELECT DISTINCT p.id, p.identity_number AS IdentityNumber, p.first_name AS FirstName, p.last_name AS LastName, p.birth_date AS BirthDate, p.gender, p.phone, p.email, p.address, p.blood_type AS BloodType, p.created_at AS CreatedAt, p.updated_at AS UpdatedAt
            FROM patients p
            INNER JOIN appointments a ON a.patient_id = p.id
            WHERE a.doctor_id = :doctorId
            ORDER BY p.last_name, p.first_name";
        var list = await conn.QueryAsync<Patient>(new CommandDefinition(sql, new { doctorId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<decimal> InsertAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO patients (id, identity_number, first_name, last_name, birth_date, gender, phone, email, address, blood_type)
            VALUES (seq_patients.NEXTVAL, :identityNumber, :firstName, :lastName, :birthDate, :gender, :phone, :email, :address, :bloodType) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("identityNumber", patient.IdentityNumber);
        cmd.Parameters.Add("firstName", patient.FirstName);
        cmd.Parameters.Add("lastName", patient.LastName);
        cmd.Parameters.Add("birthDate", patient.BirthDate);
        cmd.Parameters.Add("gender", patient.Gender ?? (object)DBNull.Value);
        cmd.Parameters.Add("phone", patient.Phone ?? (object)DBNull.Value);
        cmd.Parameters.Add("email", patient.Email ?? (object)DBNull.Value);
        cmd.Parameters.Add("address", patient.Address ?? (object)DBNull.Value);
        cmd.Parameters.Add("bloodType", patient.BloodType ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }

    public async Task UpdateAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"UPDATE patients SET identity_number = :identityNumber, first_name = :firstName, last_name = :lastName, birth_date = :birthDate, gender = :gender, phone = :phone, email = :email, address = :address, blood_type = :bloodType, updated_at = CURRENT_TIMESTAMP WHERE id = :id";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { patient.IdentityNumber, patient.FirstName, patient.LastName, patient.BirthDate, patient.Gender, patient.Phone, patient.Email, patient.Address, patient.BloodType, patient.Id }, cancellationToken: cancellationToken));
    }
}
