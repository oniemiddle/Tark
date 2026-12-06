using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

/// <summary>
/// Soft-deletes an issue and the rows that depend on it. Does not save; the
/// calling handler owns the unit of work.
/// </summary>
public sealed class IssueCascadeDeleter(
    IIssueRepository issueRepository,
    ICycleRepository cycleRepository,
    IModuleRepository moduleRepository)
{
    public async Task DeleteAsync(
        Issue issue,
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

        await issueRepository.RemoveLabelsAsync(
            issue.Id,
            cancellationToken);
        await issueRepository.RemoveBlockersAsync(
            issue.Id,
            cancellationToken);
        await issueRepository.RemoveRelationsAsync(
            issue.Id,
            cancellationToken);
        await cycleRepository.RemoveIssueLinksAsync(
            issue.Id,
            cancellationToken);
        await moduleRepository.RemoveIssueLinksAsync(
            issue.Id,
            cancellationToken);
        await issueRepository.RemoveLinksAsync(
            issue.Id,
            cancellationToken);
        await issueRepository.RemoveSequenceAsync(
            issue.Id,
            cancellationToken);

        await issueRepository.DeleteAsync(issue, cancellationToken);
    }
}
