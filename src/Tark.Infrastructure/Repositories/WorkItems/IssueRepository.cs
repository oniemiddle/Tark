using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.WorkItems;
using Tark.Infrastructure.Data;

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

    public async Task<IReadOnlyList<Issue>> ListByIdsAsync(
        IReadOnlyCollection<Guid> issueIds,
        CancellationToken cancellationToken = default)
    {
        var ids = issueIds.ToArray();
        if (ids.Length == 0)
            return [];

        return await Set
            .Where(issue => ids.Contains(issue.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<IssueBlocker>> ListBlockedIssuesAsync(
        Guid blockerId, CancellationToken cancellationToken = default) =>
        await Context.IssueBlockers.Where(b => b.BlockedById == blockerId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<IssueBlocker>> ListBlockersAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        return await Context.IssueBlockers
            .Where(blocker => blocker.BlockId == issueId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<IssueRelation>> ListRelationsAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        return await Context.IssueRelations
            .Where(relation => relation.IssueId == issueId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<IssueLink>> ListLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.IssueLinks
            .Where(link => link.IssueId == issueId)
            .ToListAsync(cancellationToken);

        // SQLite cannot order by DateTimeOffset.
        return links
            .OrderBy(link => link.CreatedAt)
            .ToArray();
    }

    public async Task<bool> AddLabelAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken = default)
    {
        var exists = await Context.IssueLabels.AnyAsync(
            link => link.IssueId == issueId && link.LabelId == labelId,
            cancellationToken);
        if (exists)
            return false;

        await Context.IssueLabels.AddAsync(
            new IssueLabel(issueId, labelId),
            cancellationToken);
        return true;
    }

    public async Task<bool> RemoveLabelAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken = default)
    {
        var link = await Context.IssueLabels.FirstOrDefaultAsync(
            item => item.IssueId == issueId && item.LabelId == labelId,
            cancellationToken);
        if (link is null)
            return false;

        Context.IssueLabels.Remove(link);
        return true;
    }

    public async Task RemoveLabelsAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.IssueLabels
            .Where(link => link.IssueId == issueId)
            .ToListAsync(cancellationToken);
        Context.IssueLabels.RemoveRange(links);
    }

    public async Task<bool> AddBlockerAsync(
        Guid issueId,
        Guid blockedById,
        CancellationToken cancellationToken = default)
    {
        var exists = await Context.IssueBlockers.AnyAsync(
            blocker => blocker.BlockId == issueId &&
                blocker.BlockedById == blockedById,
            cancellationToken);
        if (exists)
            return false;

        await Context.IssueBlockers.AddAsync(
            new IssueBlocker(issueId, blockedById),
            cancellationToken);
        return true;
    }

    public async Task<bool> RemoveBlockerAsync(
        Guid issueId,
        Guid blockedById,
        CancellationToken cancellationToken = default)
    {
        var blocker = await Context.IssueBlockers.FirstOrDefaultAsync(
            item => item.BlockId == issueId &&
                item.BlockedById == blockedById,
            cancellationToken);
        if (blocker is null)
            return false;

        Context.IssueBlockers.Remove(blocker);
        return true;
    }

    public async Task RemoveBlockersAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var blockers = await Context.IssueBlockers
            .Where(blocker => blocker.BlockId == issueId ||
                blocker.BlockedById == issueId)
            .ToListAsync(cancellationToken);
        Context.IssueBlockers.RemoveRange(blockers);
    }

    public async Task<bool> AddRelationAsync(
        Guid issueId,
        Guid relatedIssueId,
        IssueRelationType relationType,
        CancellationToken cancellationToken = default)
    {
        var exists = await Context.IssueRelations.AnyAsync(
            relation => relation.IssueId == issueId &&
                relation.RelatedIssueId == relatedIssueId &&
                relation.RelationType == relationType,
            cancellationToken);
        if (exists)
            return false;

        await Context.IssueRelations.AddAsync(
            new IssueRelation(issueId, relatedIssueId, relationType),
            cancellationToken);
        return true;
    }

    public async Task<bool> RemoveRelationAsync(
        Guid issueId,
        Guid relatedIssueId,
        IssueRelationType relationType,
        CancellationToken cancellationToken = default)
    {
        var relation = await Context.IssueRelations.FirstOrDefaultAsync(
            item => item.IssueId == issueId &&
                item.RelatedIssueId == relatedIssueId &&
                item.RelationType == relationType,
            cancellationToken);
        if (relation is null)
            return false;

        Context.IssueRelations.Remove(relation);
        return true;
    }

    public async Task RemoveRelationsAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var relations = await Context.IssueRelations
            .Where(relation => relation.IssueId == issueId ||
                relation.RelatedIssueId == issueId)
            .ToListAsync(cancellationToken);
        Context.IssueRelations.RemoveRange(relations);
    }

    public async Task<IssueLink> AddLinkAsync(
        Guid issueId,
        string title,
        string url,
        CancellationToken cancellationToken = default)
    {
        var link = new IssueLink(issueId, title, url);
        await Context.IssueLinks.AddAsync(link, cancellationToken);
        return link;
    }

    public async Task<bool> RemoveLinkAsync(
        Guid issueLinkId,
        CancellationToken cancellationToken = default)
    {
        var link = await Context.IssueLinks.FirstOrDefaultAsync(
            item => item.Id == issueLinkId,
            cancellationToken);
        if (link is null)
            return false;

        Context.IssueLinks.Remove(link);
        return true;
    }

    public async Task RemoveLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var links = await Context.IssueLinks
            .Where(link => link.IssueId == issueId)
            .ToListAsync(cancellationToken);
        Context.IssueLinks.RemoveRange(links);
    }

    public async Task AddSequenceAsync(
        Guid projectId,
        Guid issueId,
        int sequence,
        CancellationToken cancellationToken = default)
    {
        await Context.IssueSequences.AddAsync(
            new IssueSequence(projectId, issueId, sequence),
            cancellationToken);
    }

    public async Task RemoveSequenceAsync(
        Guid issueId,
        CancellationToken cancellationToken = default)
    {
        var sequences = await Context.IssueSequences
            .Where(sequence => sequence.IssueId == issueId)
            .ToListAsync(cancellationToken);
        Context.IssueSequences.RemoveRange(sequences);
    }
}
