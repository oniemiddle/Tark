using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Projects;

public sealed record GetProjectQuery(Guid ProjectId)
    : IRequest<ProjectDto?>;

public sealed class GetProjectHandler(IProjectQueries queries)
    : IRequestHandler<GetProjectQuery, ProjectDto?>
{
    public async ValueTask<ProjectDto?> Handle(
        GetProjectQuery query, CancellationToken token) =>
        await queries.FindAsync(query.ProjectId, token);
}
