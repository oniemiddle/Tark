using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;

namespace Tark.Infrastructure.Repositories.WorkItems;

public sealed class IssueRepository(AppDbContext context)
    : Repository<Issue>(context), IIssueRepository
{
    public async Task<IReadOnlyList<Issue>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(issue => issue.ProjectId == projectId)
            .OrderBy(issue => issue.SortOrder)
            .ThenBy(issue => issue.SequenceId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Issue>> ListByCycleAsync(
        Guid cycleId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from issue in Set
            join link in Context.CycleIssues on issue.Id equals link.IssueId
            where link.CycleId == cycleId
            orderby issue.SortOrder, issue.SequenceId
            select issue)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Issue>> ListByModuleAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from issue in Set
            join link in Context.ModuleIssues on issue.Id equals link.IssueId
            where link.ModuleId == moduleId
            orderby issue.SortOrder, issue.SequenceId
            select issue)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Issue>> ListSubIssuesAsync(
        Guid parentId,
        CancellationToken cancellationToken = default)
    {
        return await Set
            .Where(issue => issue.ParentId == parentId)
            .OrderBy(issue => issue.SortOrder)
            .ThenBy(issue => issue.SequenceId)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetNextSequenceAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        var currentMax = await Context.IssueSequences
            .IgnoreQueryFilters()
            .Where(sequence => sequence.ProjectId == projectId)
            .MaxAsync(
                sequence => (int?)sequence.Sequence,
                cancellationToken);

        return (currentMax ?? 0) + 1;
    }

    public async Task<IReadOnlyList<IssueDependencyGraphNode>>
        GetProjectDependencyGraphAsync(
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        var issueIds = Set
            .Where(issue => issue.ProjectId == projectId)
            .Select(issue => issue.Id);

        var blockers = await Context.IssueBlockers
            .Where(blocker => issueIds.Contains(blocker.BlockId))
            .ToListAsync(cancellationToken);

        return blockers
            .GroupBy(blocker => blocker.BlockId)
            .Select(group => new IssueDependencyGraphNode(
                group.Key,
                group.Select(blocker => blocker.BlockedById).ToArray()))
            .ToArray();
    }
}
