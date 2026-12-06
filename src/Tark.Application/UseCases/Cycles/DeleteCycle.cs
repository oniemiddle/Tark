using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Cycles;

public sealed record DeleteCycleCommand(Guid CycleId)
    : IRequest<bool>;

public sealed class DeleteCycleHandler(
    ICycleRepository repository,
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

        await repository.RemoveAllIssuesAsync(
            cycle.Id,
            cancellationToken);

        await repository.DeleteAsync(cycle, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
