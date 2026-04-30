using HBYS.Application.DTOs.Examination;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class ExaminationService : IExaminationService
{
    private readonly IExaminationNoteRepository _examinationNoteRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public ExaminationService(IExaminationNoteRepository examinationNoteRepository, IAppointmentRepository appointmentRepository)
    {
        _examinationNoteRepository = examinationNoteRepository;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<ExaminationNoteDto?> GetByAppointmentIdAsync(decimal appointmentId, CancellationToken cancellationToken = default)
    {
        var note = await _examinationNoteRepository.GetByAppointmentIdAsync(appointmentId, cancellationToken);
        return note == null ? null : new ExaminationNoteDto
        {
            Id = note.Id,
            AppointmentId = note.AppointmentId,
            DoctorId = note.DoctorId,
            Complaint = note.Complaint,
            Diagnosis = note.Diagnosis,
            Notes = note.Notes,
            CreatedAt = note.CreatedAt
        };
    }

    public async Task<ExaminationNoteDto> CreateOrUpdateAsync(CreateExaminationNoteRequest request, decimal doctorId, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken);
        if (appointment == null)
            throw new InvalidOperationException("Randevu bulunamadı.");
        if (appointment.DoctorId != doctorId)
            throw new UnauthorizedAccessException("Bu randevuya muayene notu ekleyemezsiniz.");

        var existing = await _examinationNoteRepository.GetByAppointmentIdAsync(request.AppointmentId, cancellationToken);
        if (existing != null)
        {
            existing.Complaint = request.Complaint;
            existing.Diagnosis = request.Diagnosis;
            existing.Notes = request.Notes;
            await _examinationNoteRepository.UpdateAsync(existing, cancellationToken);
            return new ExaminationNoteDto
            {
                Id = existing.Id,
                AppointmentId = existing.AppointmentId,
                DoctorId = existing.DoctorId,
                Complaint = existing.Complaint,
                Diagnosis = existing.Diagnosis,
                Notes = existing.Notes,
                CreatedAt = existing.CreatedAt
            };
        }

        var note = new ExaminationNote
        {
            AppointmentId = request.AppointmentId,
            DoctorId = doctorId,
            Complaint = request.Complaint,
            Diagnosis = request.Diagnosis,
            Notes = request.Notes
        };
        var id = await _examinationNoteRepository.InsertAsync(note, cancellationToken);
        note.Id = id;
        note.CreatedAt = DateTime.UtcNow;
        return new ExaminationNoteDto
        {
            Id = note.Id,
            AppointmentId = note.AppointmentId,
            DoctorId = note.DoctorId,
            Complaint = note.Complaint,
            Diagnosis = note.Diagnosis,
            Notes = note.Notes,
            CreatedAt = note.CreatedAt
        };
    }
}
