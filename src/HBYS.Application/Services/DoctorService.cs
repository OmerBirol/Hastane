using HBYS.Application.DTOs.Doctor;
using HBYS.Application.Interfaces;
using HBYS.Application.Interfaces.Repositories;

namespace HBYS.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IBranchRepository _branchRepository;

    public DoctorService(IDoctorRepository doctorRepository, IBranchRepository branchRepository)
    {
        _doctorRepository = doctorRepository;
        _branchRepository = branchRepository;
    }

    public async Task<DoctorDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default)
    {
        var d = await _doctorRepository.GetByIdAsync(id, cancellationToken);
        if (d == null) return null;
        var branch = await _branchRepository.GetByIdAsync(d.BranchId, cancellationToken);
        return new DoctorDto
        {
            Id = d.Id,
            UserId = d.UserId,
            BranchId = d.BranchId,
            BranchName = branch?.Name,
            Title = d.Title,
            FirstName = d.FirstName,
            LastName = d.LastName,
            Phone = d.Phone
        };
    }

    public async Task<DoctorDto?> GetByUserIdAsync(decimal userId, CancellationToken cancellationToken = default)
    {
        var d = await _doctorRepository.GetByUserIdAsync(userId, cancellationToken);
        if (d == null) return null;
        return await GetByIdAsync(d.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<DoctorDto>> GetByBranchAsync(decimal branchId, CancellationToken cancellationToken = default)
    {
        var list = await _doctorRepository.GetByBranchAsync(branchId, cancellationToken);
        var dtos = new List<DoctorDto>();
        foreach (var d in list)
            dtos.Add((await GetByIdAsync(d.Id, cancellationToken))!);
        return dtos;
    }

    public async Task<IReadOnlyList<DoctorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _doctorRepository.GetAllAsync(cancellationToken);
        var dtos = new List<DoctorDto>();
        foreach (var d in list)
            dtos.Add((await GetByIdAsync(d.Id, cancellationToken))!);
        return dtos;
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _doctorRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException("Bu kullanıcı zaten doktor olarak kayıtlı.");
        var doctor = new HBYS.Core.Entities.Doctor
        {
            UserId = request.UserId,
            BranchId = request.BranchId,
            Title = request.Title,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone
        };
        var id = await _doctorRepository.InsertAsync(doctor, cancellationToken);
        doctor.Id = id;
        return (await GetByIdAsync(id, cancellationToken))!;
    }
}
