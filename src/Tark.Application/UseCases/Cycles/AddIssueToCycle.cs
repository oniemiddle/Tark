using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Cycles;

public sealed record AddIssueToCycleCommand(
    Guid CycleId,
    Guid IssueId) : IRequest<bool>;

public sealed class AddIssueToCycleHandler(
    ICycleRepository cycleRepository,
    IIssueRepository issueRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddIssueToCycleCommand, bool>
{
    public async ValueTask<bool> Handle(
        AddIssueToCycleCommand command,
        CancellationToken cancellationToken)
    {
        var cycle = await cycleRepository.GetByIdAsync(
            command.CycleId,
            cancellationToken);
        var issue = await issueRepository.GetByIdAsync(
            command.IssueId,
            cancellationToken);

        if (cycle is null || issue is null)
            return false;

        if (cycle.ProjectId != issue.ProjectId)
            throw new InvalidOperationException(
                "Cycle and issue must belong to the same project.");

        var added = await cycleRepository.AddIssueAsync(
            cycle.Id,
            issue.Id,
            cancellationToken);

        if (!added)
            return true;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
