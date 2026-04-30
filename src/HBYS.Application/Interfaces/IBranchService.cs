using HBYS.Application.DTOs.Branch;

namespace HBYS.Application.Interfaces;

public interface IBranchService
{
    Task<BranchDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BranchDto>> GetAllAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
}
