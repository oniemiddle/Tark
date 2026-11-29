using Tark.Domain.Entities;

namespace Tark.Application.Interfaces.Repositories;

public interface IIssueRepository
{
    Task<IEnumerable<Issue>> GetAllAsync();

    Task<Issue?> GetByIdAsync(Guid id);

    Task AddAsync(Issue entity);

    Task UpdateAsync(Issue entity);

    Task DeleteAsync(Issue entity);
}
