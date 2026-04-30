using System.Security.Claims;
using HBYS.Application.DTOs.Prescription;
using HBYS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Doctor")]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionsController(IPrescriptionService prescriptionService) => _prescriptionService = prescriptionService;

    [HttpGet("{id:decimal}")]
    public async Task<ActionResult<PrescriptionDto>> GetById(decimal id, CancellationToken ct)
    {
        var p = await _prescriptionService.GetByIdAsync(id, ct);
        if (p == null) return NotFound();
        return Ok(p);
    }

    [HttpGet("patient/{patientId:decimal}")]
    public async Task<ActionResult<IReadOnlyList<PrescriptionDto>>> GetByPatient(decimal patientId, CancellationToken ct)
    {
        var list = await _prescriptionService.GetByPatientAsync(patientId, ct);
        return Ok(list);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<IReadOnlyList<PrescriptionDto>>> GetMyPrescriptions([FromQuery] string? identityNumber, CancellationToken ct)
    {
        var doctorId = await GetDoctorIdAsync(ct);
        if (!doctorId.HasValue) return Unauthorized();
        var list = await _prescriptionService.GetByDoctorAsync(doctorId.Value, identityNumber, ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<PrescriptionDto>> Create([FromBody] CreatePrescriptionRequest request, CancellationToken ct)
    {
        var doctorId = await GetDoctorIdAsync(ct);
        if (!doctorId.HasValue) return Unauthorized();
        var p = await _prescriptionService.CreateAsync(request, doctorId.Value, ct);
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    private async Task<decimal?> GetDoctorIdAsync(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return null;
        var doctorService = HttpContext.RequestServices.GetRequiredService<IDoctorService>();
        var doctor = await doctorService.GetByUserIdAsync(uid, ct);
        return doctor?.Id;
    }
}
