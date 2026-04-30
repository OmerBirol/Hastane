using HBYS.Application.DTOs.Prescription;

namespace HBYS.Application.Interfaces;

public interface IPrescriptionService
{
    Task<PrescriptionDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PrescriptionDto>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PrescriptionDto>> GetByDoctorAsync(decimal doctorId, string? identityNumber, CancellationToken cancellationToken = default);
    Task<PrescriptionDto> CreateAsync(CreatePrescriptionRequest request, decimal doctorId, CancellationToken cancellationToken = default);
}
