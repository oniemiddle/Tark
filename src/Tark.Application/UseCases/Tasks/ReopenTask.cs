using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record ReopenTaskCommand(Guid TaskId) : IRequest;

    public sealed class ReopenTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<ReopenTaskCommand>
    {
        public async ValueTask<Unit> Handle(
            ReopenTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Task '{command.TaskId}' was not found.");

            taskItem.Reopen();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
