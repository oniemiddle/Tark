using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Projects;

namespace Tark.Application.UseCases.Workspaces;

public sealed record DeleteWorkspaceCommand(Guid WorkspaceId)
    : IRequest<bool>;

public sealed class DeleteWorkspaceHandler(
    IWorkspaceRepository repository,
    IApplicationSettingsRepository settingsRepository,
    IProjectRepository projectRepository,
    ILabelRepository labelRepository,
    IProjectCascadeDeleter projectCascadeDeleter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWorkspaceCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteWorkspaceCommand command,
        CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var workspace = await repository.GetByIdAsync(
            command.WorkspaceId,
            cancellationToken);
        if (workspace is null)
            return false;

        var projects = await projectRepository.ListByWorkspaceAsync(
            workspace.Id,
            cancellationToken);
        foreach (var project in projects)
        {
            await projectCascadeDeleter.DeleteAsync(
                project.Id,
                cancellationToken);
        }

        var labels = await labelRepository.ListByWorkspaceAsync(
            workspace.Id,
            cancellationToken);
        foreach (var label in labels)
            await labelRepository.DeleteAsync(label, cancellationToken);

        var settings = await settingsRepository.FindAsync(cancellationToken);
        if (settings?.LastWorkspaceId == workspace.Id)
            settings.LastWorkspaceId = null;

        await repository.DeleteAsync(workspace, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
