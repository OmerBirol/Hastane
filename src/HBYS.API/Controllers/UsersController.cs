using HBYS.Application.DTOs.User;
using HBYS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll([FromQuery] int skip = 0, [FromQuery] int take = 50, CancellationToken ct = default)
    {
        var list = await _userService.GetAllAsync(skip, take, ct);
        return Ok(list);
    }

    [HttpGet("{id:decimal}")]
    public async Task<ActionResult<UserDto>> GetById(decimal id, CancellationToken ct)
    {
        var u = await _userService.GetByIdAsync(id, ct);
        if (u == null) return NotFound();
        return Ok(u);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var u = await _userService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = u.Id }, u);
    }

    [HttpPut("{id:decimal}")]
    public async Task<ActionResult<UserDto>> Update(decimal id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var u = await _userService.UpdateAsync(id, request, ct);
        if (u == null) return NotFound();
        return Ok(u);
    }

    [HttpPatch("{id:decimal}/active")]
    public async Task<IActionResult> SetActive(decimal id, [FromBody] bool isActive, CancellationToken ct)
    {
        var ok = await _userService.SetActiveAsync(id, isActive, ct);
        if (!ok) return NotFound();
        return NoContent();
    }
}
