using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Projects;

public sealed record GetProjectsQuery(Guid? WorkspaceId = null)
    : IRequest<IReadOnlyList<ProjectDto>>;

public sealed class GetProjectsHandler(
    IProjectRepository repository,
    ProjectMapper mapper)
    : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectDto>>
{
    public async ValueTask<IReadOnlyList<ProjectDto>> Handle(
        GetProjectsQuery query,
        CancellationToken cancellationToken)
    {
        var projects = query.WorkspaceId.HasValue
            ? await repository.ListByWorkspaceAsync(
                query.WorkspaceId.Value,
                cancellationToken)
            : await repository.GetAllAsync(cancellationToken);

        return projects
            .OrderBy(project => project.Name)
            .Select(mapper.ToDto)
            .ToArray();
    }
}
