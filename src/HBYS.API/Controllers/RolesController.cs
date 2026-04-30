using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly IRoleRepository _roleRepository;

    public RolesController(IRoleService roleService, IRoleRepository roleRepository)
    {
        _roleService = roleService;
        _roleRepository = roleRepository;
    }

    private static readonly HBYS.Application.DTOs.Role.RoleDto VeznedarFallback = new()
    {
        Id = 5,
        Name = RoleNames.Veznedar,
        Description = "Vezne/giriş personeli - randevu oluşturma, randevu ve hasta listesi görüntüleme"
    };

    /// <summary>Veznedar DB'de bulunamazsa sabit ID=5 ile döner (liste ve dropdown için).</summary>
    [HttpGet("by-name/{name}")]
    public async Task<ActionResult> GetByName(string name, CancellationToken ct)
    {
        var role = await _roleService.GetByNameAsync(name, ct);
        if (role == null && string.Equals(name, RoleNames.Veznedar, StringComparison.OrdinalIgnoreCase))
            role = VeznedarFallback;
        if (role == null) return NotFound();
        return Ok(role);
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store, no-cache";
        var list = await _roleService.GetAllAsync(ct);
        var hasVeznedar = list.Any(r => string.Equals(r.Name, RoleNames.Veznedar, StringComparison.OrdinalIgnoreCase));
        if (!hasVeznedar)
            list = list.Concat(new[] { VeznedarFallback }).OrderBy(r => r.Id).ToList();
        return Ok(list);
    }
}
