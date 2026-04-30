using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IExaminationNoteRepository
{
    Task<ExaminationNote?> GetByAppointmentIdAsync(decimal appointmentId, CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(ExaminationNote note, CancellationToken cancellationToken = default);
    Task UpdateAsync(ExaminationNote note, CancellationToken cancellationToken = default);
}
