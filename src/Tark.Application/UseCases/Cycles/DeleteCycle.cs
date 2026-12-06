using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Planning;
using Tark.Domain.Entities.Risks;

namespace Tark.Application.UseCases.Cycles;

public sealed record DeleteCycleCommand(Guid CycleId)
    : IRequest<bool>;

public sealed class DeleteCycleHandler(
    ICycleRepository repository,
    IRepository<CycleIssue> cycleIssueRepository,
    IRepository<Risk> riskRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCycleCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteCycleCommand command,
        CancellationToken cancellationToken)
    {
        var cycle = await repository.GetByIdAsync(
            command.CycleId,
            cancellationToken);
        if (cycle is null)
            return false;

        var links = await cycleIssueRepository.ListAsync(
            link => link.CycleId == cycle.Id,
            cancellationToken);
        foreach (var link in links)
            await cycleIssueRepository.DeleteAsync(link, cancellationToken);

        var risks = await riskRepository.ListAsync(
            risk => risk.CycleId == cycle.Id,
            cancellationToken);
        foreach (var risk in risks)
        {
            risk.LinkCycle(null);
            await riskRepository.UpdateAsync(risk, cancellationToken);
        }

        await repository.DeleteAsync(cycle, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
