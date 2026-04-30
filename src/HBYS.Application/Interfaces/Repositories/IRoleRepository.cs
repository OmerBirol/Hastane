using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default);
    Task InsertVeznedarIfNotExistsAsync(CancellationToken cancellationToken = default);
}
