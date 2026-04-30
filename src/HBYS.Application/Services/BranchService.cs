using HBYS.Application.DTOs.Branch;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;

namespace HBYS.Application.Services;

public class BranchService : IBranchService
{
    private readonly IBranchRepository _branchRepository;

    public BranchService(IBranchRepository branchRepository) => _branchRepository = branchRepository;

    public async Task<BranchDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var b = await _branchRepository.GetByIdAsync(id, cancellationToken);
        return b == null ? null : new BranchDto { Id = b.Id, Name = b.Name, Code = b.Code, Description = b.Description, IsActive = b.IsActive };
    }

    public async Task<IReadOnlyList<BranchDto>> GetAllAsync(bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var list = await _branchRepository.GetAllAsync(activeOnly, cancellationToken);
        return list.Select(b => new BranchDto { Id = b.Id, Name = b.Name, Code = b.Code, Description = b.Description, IsActive = b.IsActive }).ToList();
    }
}
