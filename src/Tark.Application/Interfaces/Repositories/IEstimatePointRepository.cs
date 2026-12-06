using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Interfaces.Repositories;

public interface IEstimatePointRepository : IRepository<EstimatePoint>
{
    Task<IReadOnlyList<EstimatePoint>> ListByEstimateAsync(
        Guid estimateId,
        CancellationToken cancellationToken = default);
}
