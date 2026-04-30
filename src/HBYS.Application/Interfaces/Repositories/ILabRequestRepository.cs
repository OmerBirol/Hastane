using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface ILabRequestRepository
{
    Task<LabRequest?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequest>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequest>> GetPendingAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequest>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequest>> GetByDoctorAsync(decimal doctorId, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(decimal id, string status, CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(LabRequest request, CancellationToken cancellationToken = default);
    Task InsertItemAsync(LabRequestItem item, CancellationToken cancellationToken = default);
}
