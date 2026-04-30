using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IDoctorRepository
{
    Task<Doctor?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<Doctor?> GetByUserIdAsync(decimal userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Doctor>> GetByBranchAsync(decimal branchId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Doctor>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(Doctor doctor, CancellationToken cancellationToken = default);
}
