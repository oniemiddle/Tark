using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Workspaces;

public sealed record GetWorkspaceQuery(Guid WorkspaceId)
    : IRequest<WorkspaceDto?>;

public sealed class GetWorkspaceHandler(
    IWorkspaceRepository repository,
    WorkspaceMapper mapper)
    : IRequestHandler<GetWorkspaceQuery, WorkspaceDto?>
{
    public async ValueTask<WorkspaceDto?> Handle(
        GetWorkspaceQuery query,
        CancellationToken cancellationToken)
    {
        var workspace = await repository.GetByIdAsync(
            query.WorkspaceId,
            cancellationToken);

        return workspace is null ? null : mapper.ToDto(workspace);
    }
}
