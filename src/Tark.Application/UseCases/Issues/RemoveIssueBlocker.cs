using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueBlockerCommand(
    Guid IssueId,
    Guid BlockedById) : IRequest<bool>;

public sealed class RemoveIssueBlockerHandler(
    IRepository<IssueBlocker> blockerRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueBlockerCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueBlockerCommand command,
        CancellationToken cancellationToken)
    {
        var blocker = await blockerRepository.FirstOrDefaultAsync(
            item => item.BlockId == command.IssueId &&
                item.BlockedById == command.BlockedById,
            cancellationToken);

        if (blocker is null)
            return false;

        await blockerRepository.DeleteAsync(blocker, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
