using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.Interfaces.Repositories;

public interface IIssueRepository : IRepository<Issue>
{
    Task<IReadOnlyList<Issue>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Issue>> ListByCycleAsync(
        Guid cycleId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Issue>> ListByModuleAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Issue>> ListSubIssuesAsync(
        Guid parentId,
        CancellationToken cancellationToken = default);

    Task<int> GetNextSequenceAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IssueDependencyGraphNode>>
        GetProjectDependencyGraphAsync(
            Guid projectId,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Issue>> ListByIdsAsync(
        IReadOnlyCollection<Guid> issueIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IssueBlocker>> ListBlockedIssuesAsync(
        Guid blockerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IssueBlocker>> ListBlockersAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IssueRelation>> ListRelationsAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IssueLink>> ListLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    // Labels

    Task<bool> AddLabelAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveLabelAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken = default);

    Task RemoveLabelsAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    // Blockers

    Task<bool> AddBlockerAsync(
        Guid issueId,
        Guid blockedById,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveBlockerAsync(
        Guid issueId,
        Guid blockedById,
        CancellationToken cancellationToken = default);

    Task RemoveBlockersAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    // Relations

    Task<bool> AddRelationAsync(
        Guid issueId,
        Guid relatedIssueId,
        IssueRelationType relationType,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveRelationAsync(
        Guid issueId,
        Guid relatedIssueId,
        IssueRelationType relationType,
        CancellationToken cancellationToken = default);

    Task RemoveRelationsAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    // Links

    Task<IssueLink> AddLinkAsync(
        Guid issueId,
        string title,
        string url,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveLinkAsync(
        Guid issueLinkId,
        CancellationToken cancellationToken = default);

    Task RemoveLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    // Sequence log

    Task AddSequenceAsync(
        Guid projectId,
        Guid issueId,
        int sequence,
        CancellationToken cancellationToken = default);

    Task RemoveSequenceAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);
}
