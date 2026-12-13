using Mediator;

using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Setup;

public class IsSetupCompletedQuery : IRequest<bool>;

public sealed class IsSetupCompletedHandler(
    IApplicationSettingsRepository repository)
    : IRequestHandler<IsSetupCompletedQuery, bool>
{
    async ValueTask<bool> IRequestHandler<IsSetupCompletedQuery, bool>.Handle(
        IsSetupCompletedQuery request, CancellationToken cancellationToken)
    {
        var settings = await repository.FindAsync(
            cancellationToken);

        return settings?.IsSetupCompleted == true;
    }
}
