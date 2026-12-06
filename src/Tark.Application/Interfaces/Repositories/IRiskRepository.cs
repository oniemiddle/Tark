using Tark.Domain.Entities.Risks;

namespace Tark.Application.Interfaces.Repositories;

public interface IRiskRepository : IRepository<Risk>
{
    Task<IReadOnlyList<Risk>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}
