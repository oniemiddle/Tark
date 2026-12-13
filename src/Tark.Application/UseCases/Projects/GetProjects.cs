using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Projects;

public sealed record GetProjectsQuery(Guid? WorkspaceId = null)
    : IRequest<IReadOnlyList<ProjectDto>>;

public sealed class GetProjectsHandler(IProjectQueries queries)
    : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectDto>>
{
    public async ValueTask<IReadOnlyList<ProjectDto>> Handle(
        GetProjectsQuery query, CancellationToken token) =>
        await queries.ListAsync(query.WorkspaceId, token);
}
