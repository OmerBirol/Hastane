using System.Security.Claims;
using HBYS.Application.DTOs.Lab;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LabController : ControllerBase
{
    private readonly ILabService _labService;
    private readonly ISecretaryDoctorRepository _secretaryDoctorRepository;

    public LabController(ILabService labService, ISecretaryDoctorRepository secretaryDoctorRepository)
    {
        _labService = labService;
        _secretaryDoctorRepository = secretaryDoctorRepository;
    }

    [HttpGet("requests/{id:decimal}")]
    public async Task<ActionResult<LabRequestDto>> GetRequestById(decimal id, CancellationToken ct)
    {
        var r = await _labService.GetRequestByIdAsync(id, ct);
        if (r == null) return NotFound();
        if (User.IsInRole("Secretary"))
        {
            var assignment = await GetSecretaryDoctorIdAsync(ct);
            if (!assignment.HasValue) return Forbid();
            if (r.DoctorId != assignment.Value) return NotFound();
        }
        return Ok(r);
    }

    [HttpGet("requests/pending")]
    [Authorize(Roles = "Admin,Doctor,LabPersonnel")]
    public async Task<ActionResult<IReadOnlyList<LabRequestDto>>> GetPendingRequests(CancellationToken ct)
    {
        var list = await _labService.GetPendingRequestsAsync(ct);
        return Ok(list);
    }

    [HttpGet("requests")]
    [Authorize(Roles = "Admin,Secretary,LabPersonnel")]
    public async Task<ActionResult<IReadOnlyList<LabRequestDto>>> GetAllRequests(CancellationToken ct)
    {
        if (User.IsInRole("Secretary"))
        {
            var assignment = await GetSecretaryDoctorIdAsync(ct);
            if (!assignment.HasValue)
                return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
            var listForDoctor = await _labService.GetByDoctorAsync(assignment.Value, identityNumber: null, ct);
            return Ok(listForDoctor);
        }
        var list = await _labService.GetAllRequestsAsync(ct);
        return Ok(list);
    }

    [HttpGet("requests/patient/{patientId:decimal}")]
    public async Task<ActionResult<IReadOnlyList<LabRequestDto>>> GetByPatient(decimal patientId, CancellationToken ct)
    {
        var list = await _labService.GetByPatientAsync(patientId, ct);
        if (User.IsInRole("Secretary"))
        {
            var assignment = await GetSecretaryDoctorIdAsync(ct);
            if (!assignment.HasValue) return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
            list = list.Where(r => r.DoctorId == assignment.Value).ToList();
        }
        return Ok(list);
    }

    [HttpGet("requests/my")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<IReadOnlyList<LabRequestDto>>> GetMyLabRequests([FromQuery] string? identityNumber, CancellationToken ct)
    {
        var doctorId = await GetDoctorIdAsync(ct);
        if (!doctorId.HasValue) return Unauthorized();
        var list = await _labService.GetByDoctorAsync(doctorId.Value, identityNumber, ct);
        return Ok(list);
    }

    [HttpGet("test-types")]
    public async Task<ActionResult<IReadOnlyList<LabTestTypeDto>>> GetTestTypes(CancellationToken ct)
    {
        var list = await _labService.GetTestTypesAsync(ct);
        return Ok(list);
    }

    [HttpPost("requests")]
    [Authorize(Roles = "Admin,Doctor,Secretary")]
    public async Task<ActionResult<LabRequestDto>> CreateRequest([FromBody] CreateLabRequestDto request, CancellationToken ct)
    {
        decimal? doctorId = null;
        if (User.IsInRole("Doctor"))
        {
            var resolved = await GetDoctorIdAsync(ct);
            if (!resolved.HasValue) return Unauthorized();
            doctorId = resolved.Value;
            if (!request.AppointmentId.HasValue || request.AppointmentId.Value == 0)
                return BadRequest(new { error = "Doktor tahlil isteği için randevu seçin." });
        }
        decimal? secretaryDoctor = null;
        if (User.IsInRole("Secretary"))
        {
            secretaryDoctor = await GetSecretaryDoctorIdAsync(ct);
            if (!secretaryDoctor.HasValue)
                return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
        }
        var r = await _labService.CreateRequestAsync(request, doctorId, ct, secretaryDoctor);
        return CreatedAtAction(nameof(GetRequestById), new { id = r.Id }, r);
    }

    [HttpPost("results")]
    [Authorize(Roles = "Admin,LabPersonnel")]
    public async Task<IActionResult> EnterResult([FromBody] EnterLabResultRequest request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return Unauthorized();
        await _labService.EnterResultAsync(request, uid, ct);
        return NoContent();
    }

    private async Task<decimal?> GetDoctorIdAsync(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return null;
        var doctorService = HttpContext.RequestServices.GetRequiredService<IDoctorService>();
        var doctor = await doctorService.GetByUserIdAsync(uid, ct);
        return doctor?.Id;
    }

    private async Task<decimal?> GetSecretaryDoctorIdAsync(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return null;
        return await _secretaryDoctorRepository.GetDoctorIdBySecretaryUserIdAsync(uid, ct);
    }
}
