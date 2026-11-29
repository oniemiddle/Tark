using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record GetTaskItemQuery(Guid TaskId) : IRequest<TaskItemDto?>;

    public sealed class GetTaskItemHandler(ITaskItemRepository repository, TaskItemMapper mapper)
        : IRequestHandler<GetTaskItemQuery, TaskItemDto?>
    {
        public async ValueTask<TaskItemDto?> Handle(
            GetTaskItemQuery query,
            CancellationToken cancellationToken)
        {
            var taskItem = await repository.GetByIdAsync(query.TaskId, cancellationToken);
            return taskItem is null ? null : mapper.ToDto(taskItem);
        }
    }
}
