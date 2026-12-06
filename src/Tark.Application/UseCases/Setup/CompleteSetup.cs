using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Setup;

public sealed record CompleteSetupCommand(SetupDto Setup) : IRequest;

public sealed class CompleteSetupHandler(
    IApplicationSettingsRepository repository)
    : IRequestHandler<CompleteSetupCommand>
{

    async ValueTask<Unit> IRequestHandler<CompleteSetupCommand, Unit>.Handle(
        CompleteSetupCommand request, CancellationToken cancellationToken)
    {
        var settings = await repository.GetAsync(
    cancellationToken);

        if (settings.IsSetupCompleted)
            throw new InvalidOperationException(
                "Setup has already been completed.");

        // TODO: 完成 Setup 时应创建首个 Workspace（使用 request.Setup.FirstWorkspace），
        // 并持久化 DataDirectory / Theme 等设置；当前只记录了完成状态。
        settings.IsSetupCompleted = true;

        await repository.SaveAsync(
            settings,
            cancellationToken);

        return Unit.Value;
    }
}
