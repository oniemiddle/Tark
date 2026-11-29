using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record RemoveSubTaskCommand(Guid TaskId, Guid SubTaskId) : IRequest<bool>;

    public sealed class RemoveSubTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<RemoveSubTaskCommand, bool>
    {
        public async ValueTask<bool> Handle(
            RemoveSubTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return false;

            taskItem.RemoveSubTask(command.SubTaskId);
            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
