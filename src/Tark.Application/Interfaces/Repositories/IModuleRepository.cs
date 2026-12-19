using Tark.Domain.Entities.Planning;

namespace Tark.Application.Interfaces.Repositories;

public interface IModuleRepository : IRepository<Module>
{
    Task<IReadOnlyList<Module>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Module>> ListByIssueAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<bool> AddIssueAsync(
        Guid moduleId,
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveIssueAsync(
        Guid moduleId,
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task RemoveAllIssuesAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default);

    Task RemoveIssuesAsync(
        IReadOnlyCollection<Guid> moduleIds,
        CancellationToken cancellationToken = default);

    Task RemoveIssueLinksAsync(
        Guid issueId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ModuleLink>> ListLinksAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default);

    Task<ModuleLink> AddLinkAsync(
        Guid moduleId,
        string title,
        string url,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveLinkAsync(
        Guid moduleLinkId,
        CancellationToken cancellationToken = default);

    Task RemoveAllLinksAsync(
        Guid moduleId,
        CancellationToken cancellationToken = default);

    Task RemoveLinksAsync(
        IReadOnlyCollection<Guid> moduleIds,
        CancellationToken cancellationToken = default);
}
