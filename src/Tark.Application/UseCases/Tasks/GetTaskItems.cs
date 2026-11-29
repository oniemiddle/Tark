using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record GetTaskItemsQuery : IRequest<IEnumerable<TaskItemDto>>;

    public sealed class GetTaskItemsHandler(ITaskItemRepository repository, TaskItemMapper mapper)
        : IRequestHandler<GetTaskItemsQuery, IEnumerable<TaskItemDto>>
    {
        public async ValueTask<IEnumerable<TaskItemDto>> Handle(
            GetTaskItemsQuery query,
            CancellationToken cancellationToken)
        {
            var taskItems = await repository.GetAllAsync();
            return taskItems.Select(mapper.ToDto).ToArray();
        }
    }
}
