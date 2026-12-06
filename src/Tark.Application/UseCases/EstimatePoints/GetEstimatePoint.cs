using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.EstimatePoints;

public sealed record GetEstimatePointQuery(Guid EstimatePointId)
    : IRequest<EstimatePointDto?>;

public sealed class GetEstimatePointHandler(
    IEstimatePointRepository repository,
    EstimatePointMapper mapper)
    : IRequestHandler<GetEstimatePointQuery, EstimatePointDto?>
{
    public async ValueTask<EstimatePointDto?> Handle(
        GetEstimatePointQuery query,
        CancellationToken cancellationToken)
    {
        var point = await repository.GetByIdAsync(
            query.EstimatePointId,
            cancellationToken);

        return point is null ? null : mapper.ToDto(point);
    }
}
