using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Workspaces;

public sealed record GetWorkspacesQuery
    : IRequest<IReadOnlyList<WorkspaceDto>>;

public sealed class GetWorkspacesHandler(
    IWorkspaceRepository repository,
    WorkspaceMapper mapper)
    : IRequestHandler<GetWorkspacesQuery, IReadOnlyList<WorkspaceDto>>
{
    public async ValueTask<IReadOnlyList<WorkspaceDto>> Handle(
        GetWorkspacesQuery query,
        CancellationToken cancellationToken)
    {
        var workspaces = await repository.GetAllAsync(cancellationToken);

        return workspaces
            .OrderBy(workspace => workspace.Name)
            .Select(mapper.ToDto)
            .ToArray();
    }
}
