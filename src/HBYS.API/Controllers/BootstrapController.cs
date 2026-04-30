using HBYS.Application.DTOs.User;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class BootstrapController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserService _userService;
    private readonly IWebHostEnvironment _env;

    public BootstrapController(IUserRepository userRepository, IRoleRepository roleRepository, IUserService userService, IWebHostEnvironment env)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userService = userService;
        _env = env;
    }

    /// <summary>
    /// İlk kurulum: Hiç kullanıcı yoksa admin kullanıcısı oluşturur (sadece Development).
    /// Giriş: admin / Admin123!
    /// </summary>
    [HttpPost("seed-admin")]
    public async Task<ActionResult> SeedAdmin(CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var existing = await _userRepository.GetByUsernameAsync("admin", ct);
        if (existing != null)
            return Ok(new { message = "Admin zaten mevcut." });

        var adminRole = await _roleRepository.GetByNameAsync("Admin", ct);
        if (adminRole == null)
            return BadRequest(new { error = "Admin rolü bulunamadı. Önce veritabanı şemasını çalıştırın." });

        await _userService.CreateAsync(new CreateUserRequest
        {
            Username = "admin",
            Password = "Admin123!",
            Email = "admin@hastane.local",
            RoleId = adminRole.Id
        }, ct);

        return Ok(new { message = "Admin kullanıcısı oluşturuldu. Giriş: admin / Admin123!" });
    }
}
