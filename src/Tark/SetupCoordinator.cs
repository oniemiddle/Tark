using Mediator;

using Tark.Application.UseCases.Setup;

namespace Tark;

public sealed class SetupCoordinator(
    IMediator mediator,
    SetupWindowService windowService)
{
    public async Task<bool> RunAsync(
        CancellationToken cancellationToken = default)
    {
        var completed = await mediator.Send(
            new IsSetupCompletedQuery(),
            cancellationToken);

        if (completed)
            return true;

        var result = await windowService.ShowAsync(
            cancellationToken);

        if (result is null)
            return false;

        await mediator.Send(
            new CompleteSetupCommand(result),
            cancellationToken);

        return true;
    }
}
