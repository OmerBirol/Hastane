using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    /// <summary>Hastanın bu doktorla randevusu var mı?</summary>
    Task<bool> HasAppointmentWithDoctorAsync(decimal patientId, decimal doctorId, CancellationToken cancellationToken = default);
    Task<Patient?> GetByIdentityNumberAsync(string identityNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Patient>> SearchAsync(string? search, int skip, int take, CancellationToken cancellationToken = default);
    /// <summary>Verilen doktor için en az bir randevusu olan hastalar içinde ara (sekreter kapsamı).</summary>
    Task<IReadOnlyList<Patient>> SearchByDoctorAsync(decimal doctorId, string? search, int skip, int take, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Patient>> GetByDoctorIdAsync(decimal doctorId, CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(Patient patient, CancellationToken cancellationToken = default);
    Task UpdateAsync(Patient patient, CancellationToken cancellationToken = default);
}
