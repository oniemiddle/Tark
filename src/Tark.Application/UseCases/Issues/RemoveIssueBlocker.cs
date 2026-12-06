using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueBlockerCommand(
    Guid IssueId,
    Guid BlockedById) : IRequest<bool>;

public sealed class RemoveIssueBlockerHandler(
    IIssueRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueBlockerCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueBlockerCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await repository.RemoveBlockerAsync(
            command.IssueId,
            command.BlockedById,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
