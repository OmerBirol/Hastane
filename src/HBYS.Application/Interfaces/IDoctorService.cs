using HBYS.Application.DTOs.Doctor;

namespace HBYS.Application.Interfaces;

public interface IDoctorService
{
    Task<DoctorDto?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<DoctorDto?> GetByUserIdAsync(decimal userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorDto>> GetByBranchAsync(decimal branchId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DoctorDto> CreateAsync(CreateDoctorRequest request, CancellationToken cancellationToken = default);
}
