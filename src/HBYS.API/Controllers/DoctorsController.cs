using HBYS.Application.DTOs.Doctor;
using HBYS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService) => _doctorService = doctorService;

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorRequest request, CancellationToken ct)
    {
        var d = await _doctorService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = d.Id }, d);
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(CancellationToken ct)
    {
        var list = await _doctorService.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:decimal}")]
    public async Task<ActionResult> GetById(decimal id, CancellationToken ct)
    {
        var d = await _doctorService.GetByIdAsync(id, ct);
        if (d == null) return NotFound();
        return Ok(d);
    }

    [HttpGet("branch/{branchId:decimal}")]
    public async Task<ActionResult> GetByBranch(decimal branchId, CancellationToken ct)
    {
        var list = await _doctorService.GetByBranchAsync(branchId, ct);
        return Ok(list);
    }
}
