using HBYS.Application.DTOs.Lab;

namespace HBYS.Application.Interfaces;

public interface ILabService
{
    Task<LabRequestDto?> GetRequestByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequestDto>> GetAllRequestsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequestDto>> GetPendingRequestsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequestDto>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequestDto>> GetByDoctorAsync(decimal doctorId, string? identityNumber, CancellationToken cancellationToken = default);
    /// <param name="doctorId">Doktor akışında (randevulu) oluşturan doktor kimliği.</param>
    /// <param name="secretaryRestrictedDoctorForPatientFlow">Sekreter hasta ile istek açarken yalnızca bu doktora ait en güncel randevuya bağlar.</param>
    Task<LabRequestDto> CreateRequestAsync(CreateLabRequestDto request, decimal? doctorId, CancellationToken cancellationToken = default, decimal? secretaryRestrictedDoctorForPatientFlow = null);
    Task EnterResultAsync(EnterLabResultRequest request, decimal enteredBy, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabTestTypeDto>> GetTestTypesAsync(CancellationToken cancellationToken = default);
}
