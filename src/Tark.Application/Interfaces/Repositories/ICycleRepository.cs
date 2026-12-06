using Tark.Domain.Entities.Planning;

namespace Tark.Application.Interfaces.Repositories;

public interface ICycleRepository : IRepository<Cycle>
{
    Task<IReadOnlyList<Cycle>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);
}
