using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record ReopenSubTaskCommand(Guid TaskId, Guid SubTaskId) : IRequest<bool>;

    public sealed class ReopenSubTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<ReopenSubTaskCommand, bool>
    {
        public async ValueTask<bool> Handle(
            ReopenSubTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return false;

            taskItem.ReopenSubTask(command.SubTaskId);
            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
