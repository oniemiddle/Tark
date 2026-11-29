using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record GetProjectsQuery : IRequest<IEnumerable<ProjectDto>>;

    public sealed class GetProjectsHandler(
        IProjectRepository repository,
        ProjectMapper mapper)
        : IRequestHandler<GetProjectsQuery, IEnumerable<ProjectDto>>
    {
        public async ValueTask<IEnumerable<ProjectDto>> Handle(
            GetProjectsQuery query,
            CancellationToken cancellationToken)
        {
            var projects = await repository.GetAllAsync();
            return projects.Select(mapper.ToDto).ToArray();
        }
    }
}
