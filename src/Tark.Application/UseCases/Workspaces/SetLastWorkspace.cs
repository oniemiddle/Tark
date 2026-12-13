using Mediator;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain;

namespace Tark.Application.UseCases.Workspaces;

public sealed record SetLastWorkspaceCommand(Guid? WorkspaceId) : IRequest;

public sealed class SetLastWorkspaceHandler(
    IApplicationSettingsRepository settings,
    IWorkspaceRepository workspaces,
    IUnitOfWork unitOfWork) : IRequestHandler<SetLastWorkspaceCommand>
{
    public async ValueTask<Unit> Handle(SetLastWorkspaceCommand request, CancellationToken token)
    {
        if (request.WorkspaceId is Guid id && await workspaces.GetByIdAsync(id, token) is null)
            throw new KeyNotFoundException($"Workspace '{id}' was not found.");

        var preferences = await settings.FindAsync(token);
        if (preferences?.LastWorkspaceId == request.WorkspaceId)
            return Unit.Value;

        if (preferences is null)
        {
            preferences = ApplicationSettings.CreateDefault();
            await settings.AddAsync(preferences, token);
        }

        preferences.LastWorkspaceId = request.WorkspaceId;
        await unitOfWork.SaveChangesAsync(token);
        return Unit.Value;
    }
}
