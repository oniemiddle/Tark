using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workflow;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.Workflow;

public sealed class LabelRepository(AppDbContext context)
    : Repository<Label>(context), ILabelRepository
{
    public async Task<IReadOnlyList<Label>> ListByWorkspaceAsync(
        Guid workspaceId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(label => label.WorkspaceId == workspaceId &&
                label.ProjectId == null)
            .OrderBy(label => label.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Label>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(label => label.ProjectId == projectId)
            .OrderBy(label => label.SortOrder)
            .ToListAsync(cancellationToken);
    }
}
