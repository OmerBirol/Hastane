using HBYS.Application.DTOs.Appointment;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IBranchRepository _branchRepository;

    public AppointmentService(IAppointmentRepository appointmentRepository, IPatientRepository patientRepository, IDoctorRepository doctorRepository, IBranchRepository branchRepository)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _branchRepository = branchRepository;
    }

    public async Task<AppointmentDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var a = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (a == null) return null;
        return await MapToDtoAsync(a, cancellationToken);
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetByDoctorAsync(decimal doctorId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var list = await _appointmentRepository.GetByDoctorAsync(doctorId, from, to, cancellationToken);
        var dtos = new List<AppointmentDto>();
        foreach (var a in list)
            dtos.Add(await MapToDtoAsync(a, cancellationToken));
        return dtos;
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default)
    {
        var list = await _appointmentRepository.GetByPatientAsync(patientId, cancellationToken);
        var dtos = new List<AppointmentDto>();
        foreach (var a in list)
            dtos.Add(await MapToDtoAsync(a, cancellationToken));
        return dtos;
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetByDateAsync(DateTime date, decimal? doctorId, CancellationToken cancellationToken = default)
    {
        var list = await _appointmentRepository.GetByDateAsync(date, doctorId, cancellationToken);
        var dtos = new List<AppointmentDto>();
        foreach (var a in list)
            dtos.Add(await MapToDtoAsync(a, cancellationToken));
        return dtos;
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request, decimal? createdBy, CancellationToken cancellationToken = default)
    {
        var appointment = new Appointment
        {
            PatientId = request.PatientId,
            DoctorId = request.DoctorId,
            AppointmentDate = request.AppointmentDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = "SCHEDULED",
            Notes = request.Notes,
            CreatedBy = createdBy
        };
        var id = await _appointmentRepository.InsertAsync(appointment, cancellationToken);
        appointment.Id = id;
        return (await MapToDtoAsync(appointment, cancellationToken))!;
    }

    public async Task<AppointmentDto?> UpdateStatusAsync(decimal id, string status, CancellationToken cancellationToken = default)
    {
        var a = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (a == null) return null;
        a.Status = status;
        await _appointmentRepository.UpdateAsync(a, cancellationToken);
        return await MapToDtoAsync(a, cancellationToken);
    }

    private async Task<AppointmentDto?> MapToDtoAsync(Appointment a, CancellationToken cancellationToken)
    {
        var patient = await _patientRepository.GetByIdAsync(a.PatientId, cancellationToken);
        var doctor = await _doctorRepository.GetByIdAsync(a.DoctorId, cancellationToken);
        string? branchName = null;
        if (doctor != null)
        {
            var branch = await _branchRepository.GetByIdAsync(doctor.BranchId, cancellationToken);
            branchName = branch?.Name;
        }
        return new AppointmentDto
        {
            Id = a.Id,
            PatientId = a.PatientId,
            DoctorId = a.DoctorId,
            PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : null,
            DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : null,
            BranchName = branchName,
            AppointmentDate = a.AppointmentDate,
            StartTime = a.StartTime,
            EndTime = a.EndTime,
            Status = a.Status,
            Notes = a.Notes
        };
    }
}
