using HBYS.Application.DTOs.Statistics;

namespace HBYS.Application.Interfaces;

public interface IStatisticsService
{
    Task<IReadOnlyList<DailyPatientCountDto>> GetDailyPatientCountAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorPatientStatsDto>> GetDoctorPatientStatsAsync(CancellationToken cancellationToken = default);
}
