using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Planning;

public sealed class CycleRepository(AppDbContext context)
    : Repository<Cycle>(context), ICycleRepository
{
    public async Task<IReadOnlyList<Cycle>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(cycle => cycle.ProjectId == projectId)
            .OrderBy(cycle => cycle.SortOrder)
            .ThenBy(cycle => cycle.Name)
            .ToListAsync(cancellationToken);
    }
}
