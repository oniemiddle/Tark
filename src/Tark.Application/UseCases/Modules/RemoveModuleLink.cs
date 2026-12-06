using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.UseCases.Modules;

public sealed record RemoveModuleLinkCommand(Guid ModuleLinkId)
    : IRequest<bool>;

public sealed class RemoveModuleLinkHandler(
    IRepository<ModuleLink> linkRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveModuleLinkCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveModuleLinkCommand command,
        CancellationToken cancellationToken)
    {
        var link = await linkRepository.GetByIdAsync(
            command.ModuleLinkId,
            cancellationToken);
        if (link is null)
            return false;

        await linkRepository.DeleteAsync(link, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
