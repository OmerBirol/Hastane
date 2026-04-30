using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface ILabRequestItemRepository
{
    Task<LabRequestItem?> GetByIdAsync(decimal id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LabRequestItem>> GetByRequestIdAsync(decimal labRequestId, CancellationToken cancellationToken = default);
}
