using Tark.Application;
using Tark.Application.Interfaces;
using Tark.Application.DTOs;
using Tark.Application.UseCases.Workspaces;

using Microsoft.Extensions.Logging;

using Tark.Application.UseCases.Setup;

namespace Tark;

public sealed class SetupCoordinator(
    IUseCaseDispatcher dispatcher,
    ISetupPrompt windowService,
    ILogger<SetupCoordinator> logger)
{
    public async Task<bool> RunAsync(
        CancellationToken cancellationToken = default)
    {
        var completed = await dispatcher.SendAsync(
            new IsSetupCompletedQuery(),
            cancellationToken);

        if (completed && (await dispatcher.SendAsync(new GetWorkspacesQuery(), cancellationToken)).Count > 0)
        {
            logger.LogInformation("Setup has already been completed.");
            return true;
        }

        logger.LogInformation(
            "Setup is required; showing the setup window.");

        string? errorCode = null;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await windowService.ShowAsync(cancellationToken, errorCode);
            if (result is null)
            {
                logger.LogInformation("Setup was cancelled by the user.");
                return false;
            }

            if (completed)
            {
                // The last workspace was deleted after setup.
                var create = new CreateWorkspaceCommand(new WorkspaceCreateDto(
                    result.FirstWorkspace, result.FirstWorkspace, null, null));
                errorCode = (await dispatcher.TrySendAsync(create, cancellationToken)).ErrorCode;
            }
            else
            {
                errorCode = (await dispatcher.TrySendAsync(
                    new CompleteSetupCommand(result), cancellationToken)).ErrorCode;
                if (errorCode == "setup.already_completed")
                {
                    completed = true;
                    if ((await dispatcher.SendAsync(new GetWorkspacesQuery(), cancellationToken)).Count > 0)
                        return true;
                    errorCode = null;
                    continue;
                }
            }

            if (errorCode is null)
                return true;

            logger.LogWarning("Workspace setup rejected ({Code}).", errorCode);
        }
    }
}
