using HBYS.Application.DTOs.Examination;

namespace HBYS.Application.Interfaces;

public interface IExaminationService
{
    Task<ExaminationNoteDto?> GetByAppointmentIdAsync(decimal appointmentId, CancellationToken cancellationToken = default);
    Task<ExaminationNoteDto> CreateOrUpdateAsync(CreateExaminationNoteRequest request, decimal doctorId, CancellationToken cancellationToken = default);
}
