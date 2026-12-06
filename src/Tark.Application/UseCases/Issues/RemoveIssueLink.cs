using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueLinkCommand(Guid IssueLinkId)
    : IRequest<bool>;

public sealed class RemoveIssueLinkHandler(
    IIssueRepository issueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueLinkCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueLinkCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await issueRepository.RemoveLinkAsync(
            command.IssueLinkId,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
