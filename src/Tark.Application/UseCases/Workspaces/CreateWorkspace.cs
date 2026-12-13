using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Workspaces;

public sealed record CreateWorkspaceCommand(WorkspaceCreateDto Workspace)
    : IRequest<WorkspaceDto>;

public sealed class CreateWorkspaceHandler(
    IWorkspaceRepository repository,
    IUnitOfWork unitOfWork,
    WorkspaceMapper mapper)
    : IRequestHandler<CreateWorkspaceCommand, WorkspaceDto>
{
    public async ValueTask<WorkspaceDto> Handle(
        CreateWorkspaceCommand command,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Workspace.Name) || string.IsNullOrWhiteSpace(command.Workspace.Slug))
            throw new BusinessException("workspace.name_required");

        var workspace = mapper.ToEntity(command.Workspace);

        if (await repository.SlugExistsAsync(
                workspace.Slug,
                null,
                cancellationToken))
        {
            throw new BusinessException("workspace.duplicate_slug");
        }

        await repository.AddAsync(workspace, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Workspace creation failed.");

        return mapper.ToDto(workspace);
    }
}
