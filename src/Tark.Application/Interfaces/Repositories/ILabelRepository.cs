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
}
