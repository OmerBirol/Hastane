using HBYS.Application.DTOs.User;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Constants;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class UserService : IUserService
{
    private const decimal VeznedarRoleId = 5;

    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ISecretaryDoctorRepository _secretaryDoctorRepository;

    public UserService(IUserRepository userRepository, IRoleRepository roleRepository, ISecretaryDoctorRepository secretaryDoctorRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _secretaryDoctorRepository = secretaryDoctorRepository;
    }

    private async Task<string> GetRoleNameAsync(decimal roleId, CancellationToken ct)
    {
        if (roleId == VeznedarRoleId) return RoleNames.Veznedar;
        var role = await _roleRepository.GetByIdAsync(roleId, ct);
        return role?.Name ?? "";
    }

    public async Task<UserDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null) return null;
        var roleName = await GetRoleNameAsync(user.RoleId, cancellationToken);
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            RoleId = user.RoleId,
            RoleName = roleName,
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt
        };
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(skip, take, cancellationToken);
        var dtos = new List<UserDto>();
        foreach (var user in users)
        {
            var roleName = await GetRoleNameAsync(user.RoleId, cancellationToken);
            dtos.Add(new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = roleName,
                IsActive = user.IsActive,
                LastLoginAt = user.LastLoginAt
            });
        }
        return dtos;
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException($"Kullanıcı adı zaten kullanılıyor: {request.Username}");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Email = request.Email,
            RoleId = request.RoleId,
            IsActive = true
        };
        var id = await _userRepository.InsertAsync(user, cancellationToken);
        user.Id = id;
        var roleNameForCreate = await GetRoleNameAsync(user.RoleId, cancellationToken);
        if (string.Equals(roleNameForCreate, RoleNames.Secretary, StringComparison.OrdinalIgnoreCase))
        {
            if (!request.AssignedDoctorId.HasValue || request.AssignedDoctorId.Value <= 0)
                throw new InvalidOperationException("Sekreter için doktor ataması zorunludur.");
            await _secretaryDoctorRepository.SetAssignmentAsync(user.Id, request.AssignedDoctorId.Value, cancellationToken);
        }

        // Veznedar (5) için ek rol sorgusu yok – hemen dön
        if (user.RoleId == VeznedarRoleId)
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = RoleNames.Veznedar,
                IsActive = user.IsActive
            };
        var roleName = await GetRoleNameAsync(user.RoleId, cancellationToken);
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            RoleId = user.RoleId,
            RoleName = roleName,
            IsActive = user.IsActive
        };
    }

    public async Task<UserDto?> UpdateAsync(decimal id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null) return null;
        if (request.Email != null) user.Email = request.Email;
        if (request.RoleId.HasValue) user.RoleId = request.RoleId.Value;
        if (!string.IsNullOrEmpty(request.NewPassword))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await _userRepository.UpdateAsync(user, cancellationToken);
        var roleName = await GetRoleNameAsync(user.RoleId, cancellationToken);
        if (string.Equals(roleName, RoleNames.Secretary, StringComparison.OrdinalIgnoreCase) && request.AssignedDoctorId.HasValue && request.AssignedDoctorId.Value > 0)
            await _secretaryDoctorRepository.SetAssignmentAsync(user.Id, request.AssignedDoctorId.Value, cancellationToken);
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            RoleId = user.RoleId,
            RoleName = roleName,
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt
        };
    }

    public async Task<bool> SetActiveAsync(decimal id, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null) return false;
        user.IsActive = isActive;
        await _userRepository.UpdateAsync(user, cancellationToken);
        return true;
    }
}
