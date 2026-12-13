using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Workspaces;
using Tark.Domain;
using Tark.Domain.Entities.Workspaces;

namespace Tark.Application.UseCases.Setup;

public sealed record CompleteSetupCommand(SetupDto Setup) : IRequest;

public sealed class CompleteSetupHandler(
    IApplicationSettingsRepository settingsRepository,
    IWorkspaceRepository workspaceRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteSetupCommand>
{
    async ValueTask<Unit> IRequestHandler<CompleteSetupCommand, Unit>.Handle(
        CompleteSetupCommand request, CancellationToken cancellationToken)
    {
        var settings = await settingsRepository.FindAsync(
            cancellationToken);

        if (settings is null)
        {
            settings = ApplicationSettings.CreateDefault();
            await settingsRepository.AddAsync(settings, cancellationToken);
        }

        if (settings.IsSetupCompleted)
            throw new SetupAlreadyCompletedException();

        var workspaceName = request.Setup.FirstWorkspace;

        var workspace = new Workspace(workspaceName, workspaceName);
        if (await workspaceRepository.SlugExistsAsync(workspace.Slug, null, cancellationToken))
            throw new DuplicateWorkspaceSlugException(workspace.Slug);

        await workspaceRepository.AddAsync(
            workspace,
            cancellationToken);

        // Both repositories share the scoped DbContext, so a single save commits
        // the workspace and the setup flag together.
        settings.IsSetupCompleted = true;
        settings.LastWorkspaceId = workspace.Id;

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Setup completion failed.");

        return Unit.Value;
    }
}
