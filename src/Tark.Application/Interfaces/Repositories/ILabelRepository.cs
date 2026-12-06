using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Interfaces.Repositories;

public interface ILabelRepository : IRepository<Label>
{
    Task<IReadOnlyList<Label>> ListByWorkspaceAsync(
        Guid workspaceId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Label>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Label>> ListByIssueAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task RemoveFromAllIssuesAsync(
        Guid labelId,
        CancellationToken cancellationToken = default);
}
