using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.UseCases.Cycles;

public sealed record RemoveIssueFromCycleCommand(
    Guid CycleId,
    Guid IssueId) : IRequest<bool>;

public sealed class RemoveIssueFromCycleHandler(
    IRepository<CycleIssue> cycleIssueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueFromCycleCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueFromCycleCommand command,
        CancellationToken cancellationToken)
    {
        var link = await cycleIssueRepository.FirstOrDefaultAsync(
            item => item.CycleId == command.CycleId &&
                item.IssueId == command.IssueId,
            cancellationToken);

        if (link is null)
            return false;

        await cycleIssueRepository.DeleteAsync(link, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
