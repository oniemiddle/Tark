using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Tasks;
using Tark.Domain.Entities;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public class TaskItemRepository(AppDbContext context) : ITaskItemRepository
{
    public async Task AddAsync(TaskItem taskItem)
    {
        await context.TaskItems.AddAsync(taskItem);
    }

    public Task DeleteAsync(TaskItem taskItem)
    {
        context.TaskItems.Remove(taskItem);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await context.TaskItems
            .Include("_predecessors")
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.TaskItems
            .Include("_predecessors")
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Guid?> GetProjectIdAsync(
        Guid taskItemId,
        CancellationToken cancellationToken = default)
    {
        return await (
            from taskItem in context.TaskItems
            join phase in context.Phases
                on taskItem.PhaseId equals phase.Id
            join milestone in context.Milestones
                on phase.MilestoneId equals milestone.Id
            where taskItem.Id == taskItemId
            select (Guid?)milestone.ProjectId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TaskDependencyGraphNode>>
        GetProjectDependencyGraphAsync(
            Guid projectId,
            CancellationToken cancellationToken = default)
    {
        var projectPhaseIds =
            from phase in context.Phases
            join milestone in context.Milestones
                on phase.MilestoneId equals milestone.Id
            where milestone.ProjectId == projectId
            select phase.Id;

        var taskItems = await context.TaskItems
            .Where(taskItem => projectPhaseIds.Contains(taskItem.PhaseId))
            .Include("_predecessors")
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return taskItems
            .Select(taskItem => new TaskDependencyGraphNode(
                taskItem.Id,
                taskItem.PredecessorIds))
            .ToArray();
    }

    public Task UpdateAsync(TaskItem taskItem)
    {
        context.TaskItems.Update(taskItem);
        return Task.CompletedTask;
    }
}
