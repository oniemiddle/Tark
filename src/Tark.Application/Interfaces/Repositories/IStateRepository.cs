using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Interfaces.Repositories;

public interface IStateRepository : IRepository<State>
{
    Task<IReadOnlyList<State>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<State?> GetDefaultAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}
