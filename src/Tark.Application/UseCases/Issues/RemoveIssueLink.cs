using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueLinkCommand(Guid IssueLinkId)
    : IRequest<bool>;

public sealed class RemoveIssueLinkHandler(
    IRepository<IssueLink> linkRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueLinkCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueLinkCommand command,
        CancellationToken cancellationToken)
    {
        var link = await linkRepository.GetByIdAsync(
            command.IssueLinkId,
            cancellationToken);
        if (link is null)
            return false;

        await linkRepository.DeleteAsync(link, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
