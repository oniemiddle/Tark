using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Modules;

public sealed record RemoveModuleLinkCommand(Guid ModuleLinkId)
    : IRequest<bool>;

public sealed class RemoveModuleLinkHandler(
    IModuleRepository moduleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveModuleLinkCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveModuleLinkCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await moduleRepository.RemoveLinkAsync(
            command.ModuleLinkId,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
