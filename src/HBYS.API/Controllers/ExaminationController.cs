using System.Security.Claims;
using HBYS.Application.DTOs.Examination;
using HBYS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Doctor")]
public class ExaminationController : ControllerBase
{
    private readonly IExaminationService _examinationService;

    public ExaminationController(IExaminationService examinationService) => _examinationService = examinationService;

    [HttpGet("appointment/{appointmentId:decimal}")]
    public async Task<ActionResult<ExaminationNoteDto>> GetByAppointment(decimal appointmentId, CancellationToken ct)
    {
        var note = await _examinationService.GetByAppointmentIdAsync(appointmentId, ct);
        if (note == null) return NotFound();
        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<ExaminationNoteDto>> CreateOrUpdate([FromBody] CreateExaminationNoteRequest request, CancellationToken ct)
    {
        var doctorId = await GetDoctorIdAsync(ct);
        if (!doctorId.HasValue) return Unauthorized();
        var note = await _examinationService.CreateOrUpdateAsync(request, doctorId.Value, ct);
        return Ok(note);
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
