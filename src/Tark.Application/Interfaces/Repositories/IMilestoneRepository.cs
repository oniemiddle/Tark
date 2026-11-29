using Tark.Domain.Entities;

namespace Tark.Application.Interfaces.Repositories;

public interface IMilestoneRepository
{
    Task<IEnumerable<Milestone>> GetAllAsync();

    Task<Milestone?> GetByIdAsync(Guid id);

    Task<Milestone?> GetForPhaseAsync(Guid id);

    Task<Milestone?> GetSystemDefaultForProjectAsync(Guid projectId);

    Task AddAsync(Milestone entity);

    Task UpdateAsync(Milestone entity);

    Task DeleteAsync(Milestone entity);
}
