using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record UpdateTaskCommand(Guid TaskId, TaskItemUpdateDto Task)
        : IRequest<bool>;

    public sealed class UpdateTaskHandler(
        ITaskItemRepository repository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateTaskCommand, bool>
    {
        public async ValueTask<bool> Handle(
            UpdateTaskCommand command,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(
                command.TaskId,
                cancellationToken);
            if (taskItem is null)
                return false;

            taskItem.Rename(command.Task.Name);
            taskItem.UpdateDescription(command.Task.Description);
            taskItem.SetPlannedPeriod(
                command.Task.PlannedStart,
                command.Task.PlannedEnd);

            await repository.UpdateAsync(taskItem);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
