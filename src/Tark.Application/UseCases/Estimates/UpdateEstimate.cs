using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Estimates;

public sealed record UpdateEstimateCommand(
    Guid EstimateId,
    EstimateUpdateDto Estimate) : IRequest<bool>;

public sealed class UpdateEstimateHandler(
    IEstimateRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEstimateCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateEstimateCommand command,
        CancellationToken cancellationToken)
    {
        var estimate = await repository.GetByIdAsync(
            command.EstimateId,
            cancellationToken);
        if (estimate is null)
            return false;

        var dto = command.Estimate;
        estimate.Rename(dto.Name);
        estimate.UpdateDescription(dto.Description);
        estimate.SetType(dto.Type);

        await repository.UpdateAsync(estimate, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
