using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record DeleteTaskCommand(Guid TaskId) : IRequest<bool>;

    public sealed class DeleteTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteTaskCommand, bool>
    {
        public async ValueTask<bool> Handle(
            DeleteTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return false;

            await repository.DeleteAsync(taskItem);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
