using HBYS.Application.DTOs.Role;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;

namespace HBYS.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository roleRepository) => _roleRepository = roleRepository;

    public async Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _roleRepository.GetAllAsync(cancellationToken);
        return list.Select(r => new RoleDto { Id = r.Id, Name = r.Name, Description = r.Description }).ToList();
    }

    public async Task<RoleDto?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var role = await _roleRepository.GetByNameAsync(name, cancellationToken);
        return role == null ? null : new RoleDto { Id = role.Id, Name = role.Name, Description = role.Description };
    }
}
