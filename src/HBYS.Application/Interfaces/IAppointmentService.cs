using HBYS.Application.DTOs.Appointment;

namespace HBYS.Application.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentDto>> GetByDoctorAsync(decimal doctorId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentDto>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentDto>> GetByDateAsync(DateTime date, decimal? doctorId, CancellationToken cancellationToken = default);
    Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request, decimal? createdBy, CancellationToken cancellationToken = default);
    Task<AppointmentDto?> UpdateStatusAsync(decimal id, string status, CancellationToken cancellationToken = default);
}
