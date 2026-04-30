using HBYS.Application.DTOs.Patient;

namespace HBYS.Application.Interfaces;

public interface IPatientService
{
    Task<PatientDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<PatientDto?> GetByIdentityNumberAsync(string identityNumber, CancellationToken cancellationToken = default);
    /// <param name="restrictPatientsToDoctorWithAppointment">Dolu ise sadece bu doktorla randevusu olan hastalar arasında ara (sekreter).</param>
    Task<IReadOnlyList<PatientDto>> SearchAsync(string? search, int skip, int take, CancellationToken cancellationToken = default, decimal? restrictPatientsToDoctorWithAppointment = null);
    Task<IReadOnlyList<PatientDto>> GetByDoctorIdAsync(decimal doctorId, CancellationToken cancellationToken = default);
    Task<bool> PatientSeenByDoctorAsync(decimal patientId, decimal doctorId, CancellationToken cancellationToken = default);
    Task<PatientDto> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken = default);
    Task<PatientDto?> UpdateAsync(decimal id, CreatePatientRequest request, CancellationToken cancellationToken = default);
}
