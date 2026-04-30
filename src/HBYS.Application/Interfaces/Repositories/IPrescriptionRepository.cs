using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IPrescriptionRepository
{
    Task<Prescription?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Prescription>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Prescription>> GetByDoctorAsync(decimal doctorId, CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(Prescription prescription, CancellationToken cancellationToken = default);
    Task InsertItemAsync(PrescriptionItem item, CancellationToken cancellationToken = default);
}
