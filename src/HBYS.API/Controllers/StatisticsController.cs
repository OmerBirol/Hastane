using HBYS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HBYS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService) => _statisticsService = statisticsService;

    [HttpGet("daily-patients")]
    public async Task<ActionResult> GetDailyPatientCount([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
    {
        var list = await _statisticsService.GetDailyPatientCountAsync(from, to, ct);
        return Ok(list);
    }

    [HttpGet("doctor-stats")]
    public async Task<ActionResult> GetDoctorPatientStats(CancellationToken ct)
    {
        var list = await _statisticsService.GetDoctorPatientStatsAsync(ct);
        return Ok(list);
    }
}
