using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record AddTaskDependencyCommand(
        Guid TaskId,
        Guid PredecessorId) : IRequest<bool>;

    public sealed class AddTaskDependencyHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<AddTaskDependencyCommand, bool>
    {
        public async ValueTask<bool> Handle(
            AddTaskDependencyCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return false;

            var predecessor = await repository.GetByIdAsync(
                command.PredecessorId,
                cancellationToken);
            if (predecessor is null)
                return false;

            if (taskItem.Id == predecessor.Id)
                throw new InvalidOperationException(
                    "A task cannot depend on itself.");

            var taskProjectId = await repository.GetProjectIdAsync(
                taskItem.Id,
                cancellationToken);
            var predecessorProjectId = await repository.GetProjectIdAsync(
                predecessor.Id,
                cancellationToken);
            if (!taskProjectId.HasValue ||
                taskProjectId != predecessorProjectId)
            {
                throw new InvalidOperationException(
                    "Task dependencies must belong to the same project.");
            }

            if (taskItem.PredecessorIds.Contains(predecessor.Id))
                return true;

            var dependencyGraph = await repository.GetProjectDependencyGraphAsync(
                taskProjectId.Value,
                cancellationToken);
            if (WouldCreateCycle(taskItem.Id, predecessor.Id, dependencyGraph))
            {
                throw new InvalidOperationException(
                    "Adding this dependency would create a cycle.");
            }

            taskItem.AddPredecessor(predecessor);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }

        private static bool WouldCreateCycle(
            Guid taskItemId,
            Guid predecessorId,
            IReadOnlyCollection<TaskDependencyGraphNode> dependencyGraph)
        {
            var predecessorsByTask = dependencyGraph.ToDictionary(
                node => node.TaskItemId,
                node => node.PredecessorIds);
            var pending = new Stack<Guid>();
            var visited = new HashSet<Guid>();
            pending.Push(predecessorId);

            while (pending.TryPop(out var currentId))
            {
                if (currentId == taskItemId)
                    return true;

                if (!visited.Add(currentId) ||
                    !predecessorsByTask.TryGetValue(currentId, out var predecessors))
                {
                    continue;
                }

                foreach (var currentPredecessorId in predecessors)
                    pending.Push(currentPredecessorId);
            }

            return false;
        }
    }
}
