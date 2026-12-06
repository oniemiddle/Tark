using Tark.Domain.Entities.Planning;

namespace Tark.Application.Interfaces.Repositories;

public interface IModuleRepository : IRepository<Module>
{
    Task<IReadOnlyList<Module>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}
