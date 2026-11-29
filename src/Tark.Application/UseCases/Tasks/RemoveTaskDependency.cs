using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record RemoveTaskDependencyCommand(
        Guid TaskId,
        Guid PredecessorId) : IRequest<bool>;

    public sealed class RemoveTaskDependencyHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<RemoveTaskDependencyCommand, bool>
    {
        public async ValueTask<bool> Handle(
            RemoveTaskDependencyCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null ||
                !taskItem.PredecessorIds.Contains(command.PredecessorId))
            {
                return false;
            }

            taskItem.RemovePredecessor(command.PredecessorId);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
