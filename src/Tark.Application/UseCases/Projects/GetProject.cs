using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects
{
    public sealed record GetProjectQuery(Guid ProjectId) : IRequest<ProjectDto?>;

    public sealed class GetProjectHandler(
        IProjectRepository repository,
        ProjectMapper mapper)
        : IRequestHandler<GetProjectQuery, ProjectDto?>
    {
        public async ValueTask<ProjectDto?> Handle(
            GetProjectQuery query,
            CancellationToken cancellationToken)
        {
            var project = await repository.GetByIdAsync(query.ProjectId);
            return project is null ? null : mapper.ToDto(project);
        }
    }
}
