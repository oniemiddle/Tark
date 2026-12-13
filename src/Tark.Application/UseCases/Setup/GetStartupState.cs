using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Queries;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Setup;

public sealed record GetStartupStateQuery : IRequest<StartupStateDto>;

public sealed class GetStartupStateHandler(
    IApplicationSettingsRepository settings,
    IWorkspaceQueries workspaces) : IRequestHandler<GetStartupStateQuery, StartupStateDto>
{
    public async ValueTask<StartupStateDto> Handle(GetStartupStateQuery request, CancellationToken token)
    {
        var preferences = await settings.FindAsync(token);
        var items = await workspaces.ListAsync(token);
        return new StartupStateDto(preferences?.IsSetupCompleted == true, items, preferences?.LastWorkspaceId);
    }
}
