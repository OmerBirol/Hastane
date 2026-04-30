using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HBYS.Application.DTOs.Auth;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HBYS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ISecretaryDoctorRepository _secretaryDoctorRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, IDoctorRepository doctorRepository, ISecretaryDoctorRepository secretaryDoctorRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _doctorRepository = doctorRepository;
        _secretaryDoctorRepository = secretaryDoctorRepository;
        _configuration = configuration;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user == null || !user.IsActive)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        var role = await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken);
        if (role == null)
            return null;

        decimal? doctorId = null;
        if (role.Name == RoleNames.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(user.Id, cancellationToken);
            doctorId = doctor?.Id;
        }
        else if (role.Name == RoleNames.Secretary)
        {
            doctorId = await _secretaryDoctorRepository.GetDoctorIdBySecretaryUserIdAsync(user.Id, cancellationToken);
        }

        var token = GenerateJwt(user.Id, user.Username, role.Name);
        var expiresAt = DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes());

        return new LoginResponse
        {
            Token = token,
            Username = user.Username,
            Role = role.Name,
            UserId = user.Id,
            DoctorId = doctorId,
            ExpiresAt = expiresAt
        };
    }

    private string GenerateJwt(decimal userId, string username, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetJwtSecret()));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };
        var token = new JwtSecurityToken(
            issuer: GetJwtIssuer(),
            audience: GetJwtAudience(),
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes()),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GetJwtSecret() => _configuration["Jwt:SecretKey"] ?? "HBYS-SuperSecretKey-Min32Chars!!";
    private string GetJwtIssuer() => _configuration["Jwt:Issuer"] ?? "HBYS";
    private string GetJwtAudience() => _configuration["Jwt:Audience"] ?? "HBYS-Client";
    private int GetJwtExpiryMinutes() => int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var m) ? m : 60;
}
