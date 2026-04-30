using System.Data;
using Dapper;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;
using HBYS.Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;

namespace HBYS.Infrastructure.Repositories;

public class PrescriptionRepository : IPrescriptionRepository
{
    private readonly IOracleConnectionFactory _factory;

    public PrescriptionRepository(IOracleConnectionFactory factory) => _factory = factory;

    public async Task<Prescription?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, prescription_no AS PrescriptionNo, notes, created_at AS CreatedAt FROM prescriptions WHERE id = :id";
        return await conn.QueryFirstOrDefaultAsync<Prescription>(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Prescription>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, prescription_no AS PrescriptionNo, notes, created_at AS CreatedAt FROM prescriptions WHERE patient_id = :patientId ORDER BY created_at DESC";
        var list = await conn.QueryAsync<Prescription>(new CommandDefinition(sql, new { patientId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<IReadOnlyList<Prescription>> GetByDoctorAsync(decimal doctorId, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "SELECT id, appointment_id AS AppointmentId, patient_id AS PatientId, doctor_id AS DoctorId, prescription_no AS PrescriptionNo, notes, created_at AS CreatedAt FROM prescriptions WHERE doctor_id = :doctorId ORDER BY created_at DESC";
        var list = await conn.QueryAsync<Prescription>(new CommandDefinition(sql, new { doctorId }, cancellationToken: cancellationToken));
        return list.ToList();
    }

    public async Task<decimal> InsertAsync(Prescription prescription, CancellationToken cancellationToken = default)
    {
        await using var conn = (OracleConnection)_factory.CreateConnection();
        const string sql = @"INSERT INTO prescriptions (id, appointment_id, patient_id, doctor_id, prescription_no, notes) VALUES (seq_prescriptions.NEXTVAL, :appointmentId, :patientId, :doctorId, :prescriptionNo, :notes) RETURNING id INTO :id";
        var cmd = new OracleCommand(sql, conn);
        cmd.BindByName = true;
        cmd.Parameters.Add("appointmentId", prescription.AppointmentId);
        cmd.Parameters.Add("patientId", prescription.PatientId);
        cmd.Parameters.Add("doctorId", prescription.DoctorId);
        cmd.Parameters.Add("prescriptionNo", prescription.PrescriptionNo ?? (object)DBNull.Value);
        cmd.Parameters.Add("notes", prescription.Notes ?? (object)DBNull.Value);
        var idParam = new OracleParameter("id", OracleDbType.Decimal, ParameterDirection.Output);
        cmd.Parameters.Add(idParam);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return OracleHelper.ToDecimal(idParam.Value);
    }

    public async Task InsertItemAsync(PrescriptionItem item, CancellationToken cancellationToken = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "INSERT INTO prescription_items (id, prescription_id, drug_name, dosage, frequency, duration, instructions) VALUES (seq_prescription_items.NEXTVAL, :prescriptionId, :drugName, :dosage, :frequency, :duration, :instructions)";
        await conn.ExecuteAsync(new CommandDefinition(sql, new { item.PrescriptionId, item.DrugName, item.Dosage, item.Frequency, item.Duration, item.Instructions }, cancellationToken: cancellationToken));
    }
}
