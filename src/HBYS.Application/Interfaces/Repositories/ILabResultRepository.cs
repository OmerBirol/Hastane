using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface ILabResultRepository
{
    Task<LabResult?> GetByRequestItemIdAsync(decimal labRequestItemId, CancellationToken cancellationToken = default);
    Task<decimal> InsertAsync(LabResult result, CancellationToken cancellationToken = default);
    Task UpdateAsync(LabResult result, CancellationToken cancellationToken = default);
}
