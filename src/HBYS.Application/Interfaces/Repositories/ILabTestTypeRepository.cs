using HBYS.Core.Entities;

namespace HBYS.Application.Interfaces.Repositories;

public interface ILabTestTypeRepository
{
    Task<IReadOnlyList<LabTestType>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
