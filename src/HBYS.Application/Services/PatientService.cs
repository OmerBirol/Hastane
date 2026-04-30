using HBYS.Application.DTOs.Patient;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;

    public PatientService(IPatientRepository patientRepository) => _patientRepository = patientRepository;

    public async Task<PatientDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var p = await _patientRepository.GetByIdAsync(id, cancellationToken);
        return p == null ? null : MapToDto(p);
    }

    public async Task<PatientDto?> GetByIdentityNumberAsync(string identityNumber, CancellationToken cancellationToken = default)
    {
        var p = await _patientRepository.GetByIdentityNumberAsync(identityNumber, cancellationToken);
        return p == null ? null : MapToDto(p);
    }

    public async Task<IReadOnlyList<PatientDto>> SearchAsync(string? search, int skip, int take, CancellationToken cancellationToken = default, decimal? restrictPatientsToDoctorWithAppointment = null)
    {
        var list = restrictPatientsToDoctorWithAppointment.HasValue
            ? await _patientRepository.SearchByDoctorAsync(restrictPatientsToDoctorWithAppointment.Value, search, skip, take, cancellationToken)
            : await _patientRepository.SearchAsync(search, skip, take, cancellationToken);
        return list.Select(MapToDto).ToList();
    }

    public async Task<bool> PatientSeenByDoctorAsync(decimal patientId, decimal doctorId, CancellationToken cancellationToken = default) =>
        await _patientRepository.HasAppointmentWithDoctorAsync(patientId, doctorId, cancellationToken);

    public async Task<IReadOnlyList<PatientDto>> GetByDoctorIdAsync(decimal doctorId, CancellationToken cancellationToken = default)
    {
        var list = await _patientRepository.GetByDoctorIdAsync(doctorId, cancellationToken);
        return list.Select(MapToDto).ToList();
    }

    public async Task<PatientDto> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _patientRepository.GetByIdentityNumberAsync(request.IdentityNumber, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException($"TC Kimlik No zaten kayıtlı: {request.IdentityNumber}");

        var patient = new Patient
        {
            IdentityNumber = request.IdentityNumber,
            FirstName = request.FirstName,
            LastName = request.LastName,
            BirthDate = request.BirthDate,
            Gender = request.Gender,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address,
            BloodType = request.BloodType
        };
        var id = await _patientRepository.InsertAsync(patient, cancellationToken);
        patient.Id = id;
        return MapToDto(patient);
    }

    public async Task<PatientDto?> UpdateAsync(decimal id, CreatePatientRequest request, CancellationToken cancellationToken = default)
    {
        var p = await _patientRepository.GetByIdAsync(id, cancellationToken);
        if (p == null) return null;
        p.IdentityNumber = request.IdentityNumber;
        p.FirstName = request.FirstName;
        p.LastName = request.LastName;
        p.BirthDate = request.BirthDate;
        p.Gender = request.Gender;
        p.Phone = request.Phone;
        p.Email = request.Email;
        p.Address = request.Address;
        p.BloodType = request.BloodType;
        await _patientRepository.UpdateAsync(p, cancellationToken);
        return MapToDto(p);
    }

    private static PatientDto MapToDto(Patient p) => new()
    {
        Id = p.Id,
        IdentityNumber = p.IdentityNumber,
        FirstName = p.FirstName,
        LastName = p.LastName,
        BirthDate = p.BirthDate,
        Gender = p.Gender,
        Phone = p.Phone,
        Email = p.Email,
        Address = p.Address,
        BloodType = p.BloodType
    };
}
