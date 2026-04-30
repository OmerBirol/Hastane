using HBYS.Application.DTOs.Role;

namespace HBYS.Application.Interfaces;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RoleDto?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}
