using Mediator;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Workspaces;

public sealed record GetLastWorkspaceQuery : IRequest<Guid?>;

public sealed class GetLastWorkspaceHandler(IApplicationSettingsRepository settings)
    : IRequestHandler<GetLastWorkspaceQuery, Guid?>
{
    public async ValueTask<Guid?> Handle(GetLastWorkspaceQuery request, CancellationToken token) =>
        (await settings.FindAsync(token))?.LastWorkspaceId;
}
