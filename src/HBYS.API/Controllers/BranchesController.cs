using HBYS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BranchesController : ControllerBase
{
    private readonly IBranchService _branchService;

    public BranchesController(IBranchService branchService) => _branchService = branchService;

    [HttpGet]
    public async Task<ActionResult> GetAll([FromQuery] bool activeOnly = true, CancellationToken ct = default)
    {
        var list = await _branchService.GetAllAsync(activeOnly, ct);
        return Ok(list);
    }

    [HttpGet("{id:decimal}")]
    public async Task<ActionResult> GetById(decimal id, CancellationToken ct)
    {
        var b = await _branchService.GetByIdAsync(id, ct);
        if (b == null) return NotFound();
        return Ok(b);
    }
}
