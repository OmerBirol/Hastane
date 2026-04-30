namespace HBYS.Application.Interfaces.Repositories;

public interface ISecretaryDoctorRepository
{
    Task<decimal?> GetDoctorIdBySecretaryUserIdAsync(decimal secretaryUserId, CancellationToken cancellationToken = default);
    Task SetAssignmentAsync(decimal secretaryUserId, decimal doctorId, CancellationToken cancellationToken = default);
}
