using System.Security.Claims;
using HBYS.Application.DTOs.Patient;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Doctor,Secretary,Veznedar")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly ISecretaryDoctorRepository _secretaryDoctorRepository;

    public PatientsController(IPatientService patientService, ISecretaryDoctorRepository secretaryDoctorRepository)
    {
        _patientService = patientService;
        _secretaryDoctorRepository = secretaryDoctorRepository;
    }

    /// <summary>Doktor rolü: Sadece kendi randevusuna girmiş hastaları döner.</summary>
    [HttpGet("my")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<IReadOnlyList<PatientDto>>> GetMyPatients(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return Unauthorized();
        var doctorId = await GetDoctorIdForUserAsync(uid, ct);
        if (!doctorId.HasValue) return Forbid();
        var list = await _patientService.GetByDoctorIdAsync(doctorId.Value, ct);
        return Ok(list);
    }

    [HttpGet("{id:decimal}")]
    public async Task<ActionResult<PatientDto>> GetById(decimal id, CancellationToken ct)
    {
        var p = await _patientService.GetByIdAsync(id, ct);
        if (p == null) return NotFound();
        if (User.IsInRole("Secretary"))
        {
            var assignment = await GetSecretaryDoctorIdAsync(ct);
            if (!assignment.HasValue) return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
            if (!await _patientService.PatientSeenByDoctorAsync(id, assignment.Value, ct)) return NotFound();
        }
        return Ok(p);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<PatientDto>>> Search([FromQuery] string? q, [FromQuery] int skip = 0, [FromQuery] int take = 50, CancellationToken ct = default)
    {
        decimal? secretaryDoctorId = null;
        if (User.IsInRole("Secretary"))
        {
            secretaryDoctorId = await GetSecretaryDoctorIdAsync(ct);
            if (!secretaryDoctorId.HasValue)
                return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
        }
        var list = await _patientService.SearchAsync(q, skip, take, ct, secretaryDoctorId);
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Secretary,Veznedar")]
    public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientRequest request, CancellationToken ct)
    {
        var p = await _patientService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    [HttpPut("{id:decimal}")]
    [Authorize(Roles = "Admin,Secretary")]
    public async Task<ActionResult<PatientDto>> Update(decimal id, [FromBody] CreatePatientRequest request, CancellationToken ct)
    {
        if (User.IsInRole("Secretary"))
        {
            var assignment = await GetSecretaryDoctorIdAsync(ct);
            if (!assignment.HasValue) return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
            if (!await _patientService.PatientSeenByDoctorAsync(id, assignment.Value, ct)) return NotFound();
        }
        var p = await _patientService.UpdateAsync(id, request, ct);
        if (p == null) return NotFound();
        return Ok(p);
    }

    private async Task<decimal?> GetSecretaryDoctorIdAsync(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return null;
        return await _secretaryDoctorRepository.GetDoctorIdBySecretaryUserIdAsync(uid, ct);
    }

    private async Task<decimal?> GetDoctorIdForUserAsync(decimal userId, CancellationToken ct)
    {
        var doctorService = HttpContext.RequestServices.GetRequiredService<IDoctorService>();
        var doctor = await doctorService.GetByUserIdAsync(userId, ct);
        return doctor?.Id;
    }
}
