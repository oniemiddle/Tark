using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record CompleteSubTaskCommand(Guid TaskId, Guid SubTaskId) : IRequest<bool>;

    public sealed class CompleteSubTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<CompleteSubTaskCommand, bool>
    {
        public async ValueTask<bool> Handle(
            CompleteSubTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return false;

            taskItem.CompleteSubTask(command.SubTaskId);
            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
