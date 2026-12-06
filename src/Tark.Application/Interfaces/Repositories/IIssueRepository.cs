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
}
