using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record CompleteTaskCommand(Guid TaskId) : IRequest;

    public sealed class CompleteTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<CompleteTaskCommand>
    {
        public async ValueTask<Unit> Handle(
            CompleteTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Task '{command.TaskId}' was not found.");

            taskItem.Complete();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
