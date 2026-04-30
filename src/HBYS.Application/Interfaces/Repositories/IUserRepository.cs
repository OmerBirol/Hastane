using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateLastLoginAsync(decimal userId, DateTime at, CancellationToken cancellationToken = default);
}
