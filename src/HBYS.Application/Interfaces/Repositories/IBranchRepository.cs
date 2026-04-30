using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IBranchRepository
{
    Task<Branch?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Branch>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken = default);
}
