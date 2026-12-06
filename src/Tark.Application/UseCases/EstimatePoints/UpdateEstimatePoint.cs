using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.EstimatePoints;

public sealed record UpdateEstimatePointCommand(
    Guid EstimatePointId,
    EstimatePointUpdateDto EstimatePoint) : IRequest<bool>;

public sealed class UpdateEstimatePointHandler(
    IEstimatePointRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEstimatePointCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateEstimatePointCommand command,
        CancellationToken cancellationToken)
    {
        var point = await repository.GetByIdAsync(
            command.EstimatePointId,
            cancellationToken);
        if (point is null)
            return false;

        point.UpdateDescription(command.EstimatePoint.Description);
        point.SetValue(command.EstimatePoint.Value);

        await repository.UpdateAsync(point, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
