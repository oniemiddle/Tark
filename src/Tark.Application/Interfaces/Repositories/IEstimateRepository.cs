using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Interfaces.Repositories;

public interface IEstimateRepository : IRepository<Estimate>
{
    Task<IReadOnlyList<Estimate>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}
