using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Workflow;

public sealed class StateRepository(AppDbContext context)
    : Repository<State>(context), IStateRepository
{
    public async Task<IReadOnlyList<State>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(state => state.ProjectId == projectId)
            .OrderBy(state => state.Sequence)
            .ToListAsync(cancellationToken);
    }

    public Task<State?> GetDefaultAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return Set.FirstOrDefaultAsync(
            state => state.ProjectId == projectId && state.IsDefault,
            cancellationToken);
    }
}
