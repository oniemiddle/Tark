using Tark.Domain.Entities.Projects;

namespace Tark.Application.Interfaces.Repositories;

public interface IProjectRepository : IRepository<Project>
{
    Task<Project?> GetByIdentifierAsync(
        Guid workspaceId,
        string identifier,
        CancellationToken cancellationToken = default);

    Task<bool> IdentifierExistsAsync(
        Guid workspaceId,
        string identifier,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> ListByWorkspaceAsync(
        Guid workspaceId,
        CancellationToken cancellationToken = default);
}
