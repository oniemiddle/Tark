using Tark.Domain.Entities.Planning;

namespace Tark.Application.Interfaces.Repositories;

public interface ICycleRepository : IRepository<Cycle>
{
    Task<IReadOnlyList<Cycle>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Cycle>> ListByIssueAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<bool> AddIssueAsync(
        Guid cycleId,
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveIssueAsync(
        Guid cycleId,
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task RemoveAllIssuesAsync(
        Guid cycleId,
        CancellationToken cancellationToken = default);

    Task RemoveIssuesAsync(
        IReadOnlyCollection<Guid> cycleIds,
        CancellationToken cancellationToken = default);

    Task RemoveIssueLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);
}
