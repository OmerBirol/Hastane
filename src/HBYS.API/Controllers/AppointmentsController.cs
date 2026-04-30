using System.Security.Claims;
using HBYS.Application.DTOs.Appointment;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Doctor,Secretary,Veznedar")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly ISecretaryDoctorRepository _secretaryDoctorRepository;

    public AppointmentsController(IAppointmentService appointmentService, ISecretaryDoctorRepository secretaryDoctorRepository)
    {
        _appointmentService = appointmentService;
        _secretaryDoctorRepository = secretaryDoctorRepository;
    }

    [HttpGet("{id:decimal}")]
    public async Task<ActionResult<AppointmentDto>> GetById(decimal id, CancellationToken ct)
    {
        var a = await _appointmentService.GetByIdAsync(id, ct);
        if (a == null) return NotFound();
        return Ok(a);
    }

    [HttpGet("doctor/{doctorId:decimal}")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetByDoctor(decimal doctorId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId != null && decimal.TryParse(userId, out var uid))
        {
            if (User.IsInRole("Doctor"))
            {
                var ownDoctorId = await GetDoctorIdForUserAsync(uid, ct);
                if (!ownDoctorId.HasValue || ownDoctorId.Value != doctorId) return Forbid();
            }
            else if (User.IsInRole("Secretary"))
            {
                var assignedDoctorId = await _secretaryDoctorRepository.GetDoctorIdBySecretaryUserIdAsync(uid, ct);
                if (!assignedDoctorId.HasValue || assignedDoctorId.Value != doctorId) return Forbid();
            }
        }
        var list = await _appointmentService.GetByDoctorAsync(doctorId, from, to, ct);
        return Ok(list);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetMyAppointments([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !decimal.TryParse(userId, out var uid)) return Unauthorized();
        var doctorId = await GetDoctorIdForUserAsync(uid, ct);
        if (!doctorId.HasValue) return Forbid();
        var list = await _appointmentService.GetByDoctorAsync(doctorId.Value, from, to, ct);
        return Ok(list);
    }

    [HttpGet("date")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetByDate([FromQuery] DateTime date, [FromQuery] decimal? doctorId, CancellationToken ct)
    {
        var scopedDoctorId = doctorId;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId != null && decimal.TryParse(userId, out var uid))
        {
            if (User.IsInRole("Doctor"))
            {
                scopedDoctorId = await GetDoctorIdForUserAsync(uid, ct);
            }
            else if (User.IsInRole("Secretary"))
            {
                scopedDoctorId = await _secretaryDoctorRepository.GetDoctorIdBySecretaryUserIdAsync(uid, ct);
                if (!scopedDoctorId.HasValue) return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
            }
        }
        var list = await _appointmentService.GetByDateAsync(date, scopedDoctorId, ct);
        return Ok(list);
    }

    [HttpGet("patient/{patientId:decimal}")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetByPatient(decimal patientId, CancellationToken ct)
    {
        var list = await _appointmentService.GetByPatientAsync(patientId, ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veznedar,Secretary")]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentRequest request, CancellationToken ct)
    {
        var createdBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
        decimal? createdByDecimal = decimal.TryParse(createdBy, out var cb) ? cb : null;
        if (User.IsInRole("Secretary") && createdByDecimal.HasValue)
        {
            var assignedDoctorId = await _secretaryDoctorRepository.GetDoctorIdBySecretaryUserIdAsync(createdByDecimal.Value, ct);
            if (!assignedDoctorId.HasValue)
                return BadRequest(new { error = "Sekreter için doktor ataması bulunamadı." });
            if (request.DoctorId != assignedDoctorId.Value)
                return Forbid();
        }
        var a = await _appointmentService.CreateAsync(request, createdByDecimal, ct);
        return CreatedAtAction(nameof(GetById), new { id = a.Id }, a);
    }

    [HttpPatch("{id:decimal}/status")]
    public async Task<ActionResult<AppointmentDto>> UpdateStatus(decimal id, [FromBody] UpdateAppointmentStatusRequest request, CancellationToken ct)
    {
        var a = await _appointmentService.UpdateStatusAsync(id, request.Status, ct);
        if (a == null) return NotFound();
        return Ok(a);
    }

    private async Task<decimal?> GetDoctorIdForUserAsync(decimal userId, CancellationToken ct)
    {
        var doctorService = HttpContext.RequestServices.GetRequiredService<IDoctorService>();
        var doctor = await doctorService.GetByUserIdAsync(userId, ct);
        return doctor?.Id;
    }
}
