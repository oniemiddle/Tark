using Mediator;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record StartTaskCommand(Guid TaskId) : IRequest;

    public sealed class StartTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<StartTaskCommand>
    {
        public async ValueTask<Unit> Handle(
            StartTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Task '{command.TaskId}' was not found.");

            taskItem.Start();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
