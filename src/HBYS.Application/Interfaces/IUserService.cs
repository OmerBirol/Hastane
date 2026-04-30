using HBYS.Application.DTOs.User;

namespace HBYS.Application.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserDto>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserDto?> UpdateAsync(decimal id, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task<bool> SetActiveAsync(decimal id, bool isActive, CancellationToken cancellationToken = default);
}
