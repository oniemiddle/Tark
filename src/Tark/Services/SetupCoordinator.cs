using Microsoft.Extensions.Logging;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.UseCases.Setup;
using Tark.Application.UseCases.Workspaces;

namespace Tark;

public sealed class SetupCoordinator(
    IUseCaseDispatcher dispatcher,
    ISetupPrompt windowService,
    ILogger<SetupCoordinator> logger)
{
    public async Task<StartupStateDto?> RunAsync(CancellationToken cancellationToken = default)
    {
        var state = await dispatcher.SendAsync(new GetStartupStateQuery(), cancellationToken);
        if (!state.RequiresSetup)
            return state;

        logger.LogInformation("Opening workspace setup.");
        if (!await windowService.ShowAsync(SubmitAsync, cancellationToken))
            return null;

        // A concurrent setup may already have refreshed the state in SubmitAsync.
        return state.RequiresSetup
            ? await dispatcher.SendAsync(new GetStartupStateQuery(), cancellationToken)
            : state;

        async Task SubmitAsync(SetupDto setup, CancellationToken token)
        {
            if (!state.IsSetupCompleted)
            {
                try
                {
                    await dispatcher.SendAsync(new CompleteSetupCommand(setup), token);
                    return;
                }
                catch (SetupAlreadyCompletedException)
                {
                    // Another instance completed setup while the window was open.
                    state = await dispatcher.SendAsync(new GetStartupStateQuery(), token);
                    if (!state.RequiresSetup)
                        return;
                }
            }

            var workspace = new WorkspaceCreateDto(setup.FirstWorkspace, setup.FirstWorkspace, null, null);
            await dispatcher.SendAsync(new CreateWorkspaceCommand(workspace), token);
        }
    }
}
