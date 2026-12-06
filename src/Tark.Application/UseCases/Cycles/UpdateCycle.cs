using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Cycles;

public sealed record UpdateCycleCommand(
    Guid CycleId,
    CycleUpdateDto Cycle) : IRequest<bool>;

public sealed class UpdateCycleHandler(
    ICycleRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCycleCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateCycleCommand command,
        CancellationToken cancellationToken)
    {
        var cycle = await repository.GetByIdAsync(
            command.CycleId,
            cancellationToken);
        if (cycle is null)
            return false;

        var dto = command.Cycle;
        cycle.Rename(dto.Name);
        cycle.UpdateDescription(dto.Description);
        cycle.SetDates(dto.StartDate, dto.EndDate);
        cycle.SetSortOrder(dto.SortOrder);

        await repository.UpdateAsync(cycle, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
