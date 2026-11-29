using Tark.Domain.Entities;

namespace Tark.Application.Interfaces.Repositories;

public interface IRiskRepository
{
    Task<IEnumerable<Risk>> GetAllAsync();

    Task<Risk?> GetByIdAsync(Guid id);

    Task AddAsync(Risk entity);

    Task UpdateAsync(Risk entity);

    Task DeleteAsync(Risk entity);
}
