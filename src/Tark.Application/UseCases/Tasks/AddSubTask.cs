using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record AddSubTaskCommand(Guid TaskId, string Name) : IRequest<Guid?>;

    public sealed class AddSubTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<AddSubTaskCommand, Guid?>
    {
        public async ValueTask<Guid?> Handle(
            AddSubTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return null;

            var subTaskId = taskItem.AddSubTask(command.Name);
            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0 ? subTaskId : null;
        }
    }
}
