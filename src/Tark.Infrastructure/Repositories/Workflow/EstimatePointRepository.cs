using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Workflow;

public sealed class EstimatePointRepository(AppDbContext context)
    : Repository<EstimatePoint>(context), IEstimatePointRepository
{
    public async Task<IReadOnlyList<EstimatePoint>> ListByEstimateAsync(
        Guid estimateId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(point => point.EstimateId == estimateId)
            .OrderBy(point => point.Key)
            .ToListAsync(cancellationToken);
    }
}
