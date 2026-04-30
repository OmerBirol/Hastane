using HBYS.Application.DTOs.Lab;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;
using HBYS.Core.Entities;

namespace HBYS.Application.Services;

public class LabService : ILabService
{
    private readonly ILabRequestRepository _labRequestRepository;
    private readonly ILabRequestItemRepository _labRequestItemRepository;
    private readonly ILabResultRepository _labResultRepository;
    private readonly ILabTestTypeRepository _labTestTypeRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public LabService(ILabRequestRepository labRequestRepository, ILabRequestItemRepository labRequestItemRepository, ILabResultRepository labResultRepository, ILabTestTypeRepository labTestTypeRepository, IPatientRepository patientRepository, IAppointmentRepository appointmentRepository)
    {
        _labRequestRepository = labRequestRepository;
        _labRequestItemRepository = labRequestItemRepository;
        _labResultRepository = labResultRepository;
        _labTestTypeRepository = labTestTypeRepository;
        _patientRepository = patientRepository;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<LabRequestDto?> GetRequestByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var req = await _labRequestRepository.GetByIdAsync(id, cancellationToken);
        if (req == null) return null;
        return await MapRequestToDtoAsync(req, cancellationToken);
    }

    public async Task<IReadOnlyList<LabRequestDto>> GetPendingRequestsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _labRequestRepository.GetPendingAsync(cancellationToken);
        var dtos = new List<LabRequestDto>();
        foreach (var req in list)
            dtos.Add((await MapRequestToDtoAsync(req, cancellationToken))!);
        return dtos;
    }

    public async Task<IReadOnlyList<LabRequestDto>> GetAllRequestsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _labRequestRepository.GetAllAsync(cancellationToken);
        var dtos = new List<LabRequestDto>();
        foreach (var req in list)
            dtos.Add((await MapRequestToDtoAsync(req, cancellationToken))!);
        return dtos;
    }

    public async Task<IReadOnlyList<LabRequestDto>> GetByPatientAsync(decimal patientId, CancellationToken cancellationToken = default)
    {
        var list = await _labRequestRepository.GetByPatientAsync(patientId, cancellationToken);
        var dtos = new List<LabRequestDto>();
        foreach (var req in list)
            dtos.Add((await MapRequestToDtoAsync(req, cancellationToken))!);
        return dtos;
    }

    public async Task<IReadOnlyList<LabRequestDto>> GetByDoctorAsync(decimal doctorId, string? identityNumber, CancellationToken cancellationToken = default)
    {
        var list = await _labRequestRepository.GetByDoctorAsync(doctorId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(identityNumber))
        {
            var queryIdentity = NormalizeIdentityNumber(identityNumber);
            if (string.IsNullOrWhiteSpace(queryIdentity))
                return [];

            var filtered = new List<LabRequest>();
            foreach (var req in list)
            {
                var patient = await _patientRepository.GetByIdAsync(req.PatientId, cancellationToken);
                if (patient == null) continue;

                var patientIdentity = NormalizeIdentityNumber(patient.IdentityNumber);
                if (!string.IsNullOrWhiteSpace(patientIdentity) && patientIdentity.Contains(queryIdentity, StringComparison.Ordinal))
                    filtered.Add(req);
            }
            list = filtered;
        }
        var dtos = new List<LabRequestDto>();
        foreach (var req in list)
            dtos.Add((await MapRequestToDtoAsync(req, cancellationToken))!);
        return dtos;
    }

    public async Task<LabRequestDto> CreateRequestAsync(CreateLabRequestDto request, decimal? doctorId, CancellationToken cancellationToken = default, decimal? secretaryRestrictedDoctorForPatientFlow = null)
    {
        decimal patientId;
        decimal? appointmentId = null;
        decimal? doctorIdVal = null;

        if (request.PatientId.HasValue && request.PatientId.Value > 0)
        {
            // Sekreter akışı: hasta seçimi ile gelir.
            // Bazı kurulumlarda lab_requests.appointment_id/doctor_id NOT NULL olduğu için
            // hastanın (atanmış sekretere göre filtrelenebilen) güncel randevusundan bu alanları doldururuz.
            var patient = await _patientRepository.GetByIdAsync(request.PatientId.Value, cancellationToken);
            if (patient == null)
                throw new InvalidOperationException("Hasta bulunamadı.");
            patientId = patient.Id;

            var appointments = await _appointmentRepository.GetByPatientAsync(patientId, cancellationToken);
            Appointment? latestAppointment;
            if (secretaryRestrictedDoctorForPatientFlow.HasValue)
            {
                latestAppointment = appointments.FirstOrDefault(a => a.DoctorId == secretaryRestrictedDoctorForPatientFlow.Value);
                if (latestAppointment == null)
                    throw new InvalidOperationException("Bu hasta atanmış doktorunuz için randevulu değil. Önce o doktorla randevu oluşturun.");
            }
            else
                latestAppointment = appointments.FirstOrDefault();

            if (latestAppointment != null)
            {
                appointmentId = latestAppointment.Id;
                doctorIdVal = latestAppointment.DoctorId;
            }
            else
            {
                throw new InvalidOperationException("Bu hasta için randevu bulunamadı. Tahlil isteği oluşturmadan önce randevu oluşturun.");
            }
        }
        else if (request.AppointmentId.HasValue && request.AppointmentId.Value > 0 && doctorId.HasValue)
        {
            // Doktor akışı: randevu üzerinden
            var appointment = await _appointmentRepository.GetByIdAsync(request.AppointmentId.Value, cancellationToken);
            if (appointment == null)
                throw new InvalidOperationException("Randevu bulunamadı.");
            if (appointment.DoctorId != doctorId.Value)
                throw new UnauthorizedAccessException("Bu randevu size ait değil.");
            patientId = appointment.PatientId;
            appointmentId = appointment.Id;
            doctorIdVal = doctorId;
        }
        else
            throw new InvalidOperationException("Hasta veya (randevu + doktor) gerekli.");

        if (request.TestTypeIds == null || request.TestTypeIds.Count == 0)
            throw new InvalidOperationException("En az bir tahlil türü seçin.");

        var labRequest = new LabRequest
        {
            AppointmentId = appointmentId,
            PatientId = patientId,
            DoctorId = doctorIdVal,
            Status = "PENDING",
            Notes = request.Notes
        };
        var id = await _labRequestRepository.InsertAsync(labRequest, cancellationToken);
        labRequest.Id = id;

        foreach (var testTypeId in request.TestTypeIds)
        {
            await _labRequestRepository.InsertItemAsync(new LabRequestItem { LabRequestId = id, TestTypeId = testTypeId }, cancellationToken);
        }

        return (await MapRequestToDtoAsync(labRequest, cancellationToken))!;
    }

    public async Task EnterResultAsync(EnterLabResultRequest request, decimal enteredBy, CancellationToken cancellationToken = default)
    {
        var item = await _labRequestItemRepository.GetByIdAsync(request.LabRequestItemId, cancellationToken);
        if (item == null)
            throw new InvalidOperationException("Tahlil istek kalemi bulunamadı.");

        var existing = await _labResultRepository.GetByRequestItemIdAsync(request.LabRequestItemId, cancellationToken);
        if (existing != null)
        {
            existing.ResultValue = request.ResultValue;
            existing.ResultUnit = request.ResultUnit;
            existing.ReferenceRange = request.ReferenceRange;
            existing.Notes = request.Notes;
            existing.Status = "COMPLETED";
            existing.PerformedAt = DateTime.UtcNow;
            existing.EnteredBy = enteredBy;
            await _labResultRepository.UpdateAsync(existing, cancellationToken);
        }
        else
        {
            await _labResultRepository.InsertAsync(new LabResult
            {
                LabRequestItemId = request.LabRequestItemId,
                ResultValue = request.ResultValue,
                ResultUnit = request.ResultUnit,
                ReferenceRange = request.ReferenceRange,
                Notes = request.Notes,
                Status = "COMPLETED",
                PerformedAt = DateTime.UtcNow,
                EnteredBy = enteredBy
            }, cancellationToken);
        }

        var labRequest = await _labRequestRepository.GetByIdAsync(item.LabRequestId, cancellationToken);
        if (labRequest != null)
        {
            var requestItems = await _labRequestItemRepository.GetByRequestIdAsync(labRequest.Id, cancellationToken);
            var allCompleted = true;
            foreach (var requestItem in requestItems)
            {
                var result = await _labResultRepository.GetByRequestItemIdAsync(requestItem.Id, cancellationToken);
                if (result == null || !string.Equals(result.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase))
                {
                    allCompleted = false;
                    break;
                }
            }

            var targetStatus = allCompleted ? "COMPLETED" : "IN_PROGRESS";
            if (!string.Equals(labRequest.Status, targetStatus, StringComparison.OrdinalIgnoreCase))
                await _labRequestRepository.UpdateStatusAsync(labRequest.Id, targetStatus, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<LabTestTypeDto>> GetTestTypesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _labTestTypeRepository.GetAllActiveAsync(cancellationToken);
        return list.Select(t => new LabTestTypeDto { Id = t.Id, Code = t.Code, Name = t.Name, Unit = t.Unit, ReferenceRange = t.ReferenceRange }).ToList();
    }

    private async Task<LabRequestDto?> MapRequestToDtoAsync(LabRequest req, CancellationToken cancellationToken)
    {
        var patient = await _patientRepository.GetByIdAsync(req.PatientId, cancellationToken);
        var items = await _labRequestItemRepository.GetByRequestIdAsync(req.Id, cancellationToken);
        var itemDtos = new List<LabRequestItemDto>();
        foreach (var i in items)
        {
            var result = await _labResultRepository.GetByRequestItemIdAsync(i.Id, cancellationToken);
            itemDtos.Add(new LabRequestItemDto
            {
                Id = i.Id,
                TestTypeId = i.TestTypeId,
                Result = result != null ? new LabResultDto { Id = result.Id, ResultValue = result.ResultValue, ResultUnit = result.ResultUnit, ReferenceRange = result.ReferenceRange, Status = result.Status, PerformedAt = result.PerformedAt } : null
            });
        }
        return new LabRequestDto
        {
            Id = req.Id,
            PatientId = req.PatientId,
            PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : null,
            DoctorId = req.DoctorId,
            RequestDate = req.RequestDate,
            Status = req.Status,
            Items = itemDtos
        };
    }

    private static string NormalizeIdentityNumber(string? identityNumber)
        => new((identityNumber ?? string.Empty).Where(char.IsDigit).ToArray());
}
