using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workflow;
using Tark.Domain.Entities.WorkItems;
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

    public async Task<IReadOnlyList<Label>> ListByIssueAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from link in Context.IssueLabels
            join label in Set on link.LabelId equals label.Id
            where link.IssueId == issueId
            orderby label.SortOrder, label.Name
            select label)
            .ToListAsync(cancellationToken);
    }

    public async Task RemoveFromAllIssuesAsync(
        Guid labelId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.IssueLabels
            .Where(link => link.LabelId == labelId)
            .ToListAsync(cancellationToken);
        Context.IssueLabels.RemoveRange(links);
    }
}
