using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Cycles;

public sealed record RemoveIssueFromCycleCommand(
    Guid CycleId,
    Guid IssueId) : IRequest<bool>;

public sealed class RemoveIssueFromCycleHandler(
    ICycleRepository cycleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueFromCycleCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueFromCycleCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await cycleRepository.RemoveIssueAsync(
            command.CycleId,
            command.IssueId,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
