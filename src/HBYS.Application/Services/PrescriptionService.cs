using HBYS.Application.DTOs.Prescription;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;

    public PrescriptionService(IPrescriptionRepository prescriptionRepository, IAppointmentRepository appointmentRepository, IPatientRepository patientRepository, IDoctorRepository doctorRepository)
    {
        _prescriptionRepository = prescriptionRepository;
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
    }

    public async Task<PrescriptionDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var pr = await _prescriptionRepository.GetByIdAsync(id, cancellationToken);
        if (pr == null) return null;
        return await MapToDtoAsync(pr, cancellationToken);
    }

    public async Task<IReadOnlyList<PrescriptionDto>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default)
    {
        var list = await _prescriptionRepository.GetByPatientAsync(patientId, cancellationToken);
        var dtos = new List<PrescriptionDto>();
        foreach (var pr in list)
            dtos.Add((await MapToDtoAsync(pr, cancellationToken))!);
        return dtos;
    }

    public async Task<IReadOnlyList<PrescriptionDto>> GetByDoctorAsync(decimal doctorId, string? identityNumber, CancellationToken cancellationToken = default)
    {
        var list = await _prescriptionRepository.GetByDoctorAsync(doctorId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(identityNumber))
        {
            var queryIdentity = NormalizeIdentityNumber(identityNumber);
            if (string.IsNullOrWhiteSpace(queryIdentity))
                return [];

            var filtered = new List<Prescription>();
            foreach (var pr in list)
            {
                var patient = await _patientRepository.GetByIdAsync(pr.PatientId, cancellationToken);
                if (patient == null) continue;

                var patientIdentity = NormalizeIdentityNumber(patient.IdentityNumber);
                if (!string.IsNullOrWhiteSpace(patientIdentity) && patientIdentity.Contains(queryIdentity, StringComparison.Ordinal))
                    filtered.Add(pr);
            }
            list = filtered;
        }
        var dtos = new List<PrescriptionDto>();
        foreach (var pr in list)
            dtos.Add((await MapToDtoAsync(pr, cancellationToken))!);
        return dtos;
    }

    private static string NormalizeIdentityNumber(string? identityNumber)
        => new((identityNumber ?? string.Empty).Where(char.IsDigit).ToArray());

    public async Task<PrescriptionDto> CreateAsync(CreatePrescriptionRequest request, decimal doctorId, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken);
        if (appointment == null)
            throw new InvalidOperationException("Randevu bulunamadı.");
        if (appointment.DoctorId != doctorId)
            throw new UnauthorizedAccessException("Bu randevu için reçete yazamazsınız.");

        var prescriptionNo = $"RX-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var prescription = new Prescription
        {
            AppointmentId = request.AppointmentId,
            PatientId = appointment.PatientId,
            DoctorId = doctorId,
            PrescriptionNo = prescriptionNo,
            Notes = request.Notes
        };
        var id = await _prescriptionRepository.InsertAsync(prescription, cancellationToken);
        prescription.Id = id;

        foreach (var item in request.Items)
        {
            await _prescriptionRepository.InsertItemAsync(new PrescriptionItem
            {
                PrescriptionId = id,
                DrugName = item.DrugName,
                Dosage = item.Dosage,
                Frequency = item.Frequency,
                Duration = item.Duration,
                Instructions = item.Instructions
            }, cancellationToken);
        }

        return (await MapToDtoAsync(prescription, cancellationToken))!;
    }

    private async Task<PrescriptionDto?> MapToDtoAsync(Prescription pr, CancellationToken cancellationToken)
    {
        var patient = await _patientRepository.GetByIdAsync(pr.PatientId, cancellationToken);
        var doctor = await _doctorRepository.GetByIdAsync(pr.DoctorId, cancellationToken);
        return new PrescriptionDto
        {
            Id = pr.Id,
            PrescriptionNo = pr.PrescriptionNo,
            PatientId = pr.PatientId,
            PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : null,
            DoctorId = pr.DoctorId,
            DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : null,
            CreatedAt = pr.CreatedAt,
            Items = [] // Lazy load items if needed via separate endpoint
        };
    }
}
