using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Workflow;

public sealed class EstimateRepository(AppDbContext context)
    : Repository<Estimate>(context), IEstimateRepository
{
    public async Task<IReadOnlyList<Estimate>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(estimate => estimate.ProjectId == projectId)
            .OrderBy(estimate => estimate.Name)
            .ToListAsync(cancellationToken);
    }
}
