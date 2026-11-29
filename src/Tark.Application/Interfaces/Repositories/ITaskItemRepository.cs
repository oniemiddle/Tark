using Tark.Domain.Entities;
using Tark.Application.UseCases.Tasks;

namespace Tark.Application.Interfaces.Repositories;

public interface ITaskItemRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync();

    Task<TaskItem?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Guid?> GetProjectIdAsync(
        Guid taskItemId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskDependencyGraphNode>> GetProjectDependencyGraphAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(TaskItem entity);

    Task UpdateAsync(TaskItem entity);

    Task DeleteAsync(TaskItem entity);
}
