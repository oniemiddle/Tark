using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Workspaces;

public sealed record UpdateWorkspaceCommand(
    Guid WorkspaceId,
    WorkspaceUpdateDto Workspace) : IRequest<bool>;

public sealed class UpdateWorkspaceHandler(
    IWorkspaceRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWorkspaceCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateWorkspaceCommand command,
        CancellationToken cancellationToken)
    {
        var workspace = await repository.GetByIdAsync(
            command.WorkspaceId,
            cancellationToken);
        if (workspace is null)
            return false;

        var dto = command.Workspace;
        var normalizedSlug = dto.Slug.Trim().ToLowerInvariant()
            .Replace(' ', '-');

        if (await repository.SlugExistsAsync(
                normalizedSlug,
                workspace.Id,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "Workspace slug already exists.");
        }

        workspace.Rename(dto.Name);
        workspace.UpdateSlug(dto.Slug);
        workspace.UpdateBranding(dto.Logo, dto.Timezone);

        await repository.UpdateAsync(workspace, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
