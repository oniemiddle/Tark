using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Workspaces;

public sealed record GetWorkspacesQuery
    : IRequest<IReadOnlyList<WorkspaceDto>>;

public sealed class GetWorkspacesHandler(IWorkspaceQueries queries)
    : IRequestHandler<GetWorkspacesQuery, IReadOnlyList<WorkspaceDto>>
{
    public async ValueTask<IReadOnlyList<WorkspaceDto>> Handle(
        GetWorkspacesQuery query, CancellationToken token) =>
        await queries.ListAsync(token);
}
