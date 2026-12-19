using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;
using Tark.Infrastructure.Data;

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

    public async Task<IReadOnlyList<Cycle>> ListByIssueAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        return await Context.CycleIssues
            .Where(link => link.IssueId == issueId)
            .Join(Set, link => link.CycleId, cycle => cycle.Id, (_, cycle) => cycle)
            .OrderBy(cycle => cycle.SortOrder)
            .ThenBy(cycle => cycle.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AddIssueAsync(
        Guid cycleId,
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var exists = await Context.CycleIssues.AnyAsync(
            link => link.CycleId == cycleId && link.IssueId == issueId,
            cancellationToken);
        if (exists)
            return false;

        await Context.CycleIssues.AddAsync(
            new CycleIssue(cycleId, issueId),
            cancellationToken);
        return true;
    }

    public async Task<bool> RemoveIssueAsync(
        Guid cycleId,
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var link = await Context.CycleIssues.FirstOrDefaultAsync(
            item => item.CycleId == cycleId && item.IssueId == issueId,
            cancellationToken);
        if (link is null)
            return false;

        Context.CycleIssues.Remove(link);
        return true;
    }

    public async Task RemoveAllIssuesAsync(
        Guid cycleId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.CycleIssues
            .Where(link => link.CycleId == cycleId)
            .ToListAsync(cancellationToken);
        Context.CycleIssues.RemoveRange(links);
    }

    public async Task RemoveIssuesAsync(
        IReadOnlyCollection<Guid> cycleIds,
        CancellationToken cancellationToken = default)
    {
        var ids = cycleIds.ToArray();
        var links = await Context.CycleIssues
            .Where(link => ids.Contains(link.CycleId))
            .ToListAsync(cancellationToken);
        Context.CycleIssues.RemoveRange(links);
    }

    public async Task RemoveIssueLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.CycleIssues
            .Where(link => link.IssueId == issueId)
            .ToListAsync(cancellationToken);
        Context.CycleIssues.RemoveRange(links);
    }
}
