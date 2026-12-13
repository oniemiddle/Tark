using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;

namespace Tark.Application.UseCases.Workspaces;

public sealed record GetWorkspaceQuery(Guid WorkspaceId)
    : IRequest<WorkspaceDto?>;

public sealed class GetWorkspaceHandler(IWorkspaceQueries queries)
    : IRequestHandler<GetWorkspaceQuery, WorkspaceDto?>
{
    public async ValueTask<WorkspaceDto?> Handle(
        GetWorkspaceQuery query, CancellationToken token) =>
        await queries.FindAsync(query.WorkspaceId, token);
}
