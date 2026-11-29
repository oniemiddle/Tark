using Tark.Domain.Entities;

namespace Tark.Application.Interfaces.Repositories;

public interface IPhaseRepository
{
    Task<IEnumerable<Phase>> GetAllAsync();

    Task<Phase?> GetByIdAsync(Guid id);

    Task<Phase?> GetForTaskItemAsync(Guid id);

    Task<Phase?> GetSystemDefaultForMilestoneAsync(Guid milestoneId);

    Task AddAsync(Phase entity);

    Task UpdateAsync(Phase entity);

    Task DeleteAsync(Phase entity);
}
