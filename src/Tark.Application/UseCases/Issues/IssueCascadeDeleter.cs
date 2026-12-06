using System.Linq.Expressions;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Common;
using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Risks;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

/// <summary>
/// Soft-deletes an issue and the rows that depend on it. Does not save; the
/// calling handler owns the unit of work.
/// </summary>
public sealed class IssueCascadeDeleter(
    IIssueRepository issueRepository,
    IRepository<IssueLabel> issueLabelRepository,
    IRepository<IssueBlocker> blockerRepository,
    IRepository<IssueRelation> relationRepository,
    IRepository<CycleIssue> cycleIssueRepository,
    IRepository<ModuleIssue> moduleIssueRepository,
    IRepository<IssueVersion> versionRepository,
    IRepository<IssueDescriptionVersion> descriptionVersionRepository,
    IRepository<IssueLink> linkRepository,
    IRepository<IssueSequence> sequenceRepository,
    IRiskRepository riskRepository)
{
    public async Task DeleteAsync(
        Issue issue,
        CancellationToken cancellationToken)
    {
        var risks = await riskRepository.ListByProjectAsync(
            issue.ProjectId,
            cancellationToken);
        await DeleteAsync(issue, risks, cancellationToken);
    }

    /// <summary>
    /// Deletes an issue and its dependents, unlinking it from the supplied
    /// project risks. Callers that delete the project's risks themselves can
    /// pass an empty collection.
    /// </summary>
    public async Task DeleteAsync(
        Issue issue,
        IReadOnlyList<Risk> projectRisks,
        CancellationToken cancellationToken)
    {
        var children = await issueRepository.ListSubIssuesAsync(
            issue.Id,
            cancellationToken);
        foreach (var child in children)
        {
            child.SetParent(null);
            await issueRepository.UpdateAsync(child, cancellationToken);
        }

        await DeleteAllAsync(
            issueLabelRepository,
            link => link.IssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            blockerRepository,
            blocker => blocker.BlockId == issue.Id ||
                blocker.BlockedById == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            relationRepository,
            relation => relation.IssueId == issue.Id ||
                relation.RelatedIssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            cycleIssueRepository,
            link => link.IssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            moduleIssueRepository,
            link => link.IssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            versionRepository,
            version => version.IssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            descriptionVersionRepository,
            version => version.IssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            linkRepository,
            link => link.IssueId == issue.Id,
            cancellationToken);
        await DeleteAllAsync(
            sequenceRepository,
            sequence => sequence.IssueId == issue.Id,
            cancellationToken);

        foreach (var risk in projectRisks.Where(
            risk => risk.IssueId == issue.Id))
        {
            risk.LinkIssue(null);
            await riskRepository.UpdateAsync(risk, cancellationToken);
        }

        await issueRepository.DeleteAsync(issue, cancellationToken);
    }

    private static async Task DeleteAllAsync<TEntity>(
        IRepository<TEntity> repository,
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken)
        where TEntity : Entity
    {
        var entities = await repository.ListAsync(
            predicate,
            cancellationToken);
        foreach (var entity in entities)
            await repository.DeleteAsync(entity, cancellationToken);
    }
}
