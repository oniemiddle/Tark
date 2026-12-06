using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.EstimatePoints;

public sealed record GetEstimatePointsQuery(Guid EstimateId)
    : IRequest<IReadOnlyList<EstimatePointDto>>;

public sealed class GetEstimatePointsHandler(
    IEstimatePointRepository repository,
    EstimatePointMapper mapper)
    : IRequestHandler<GetEstimatePointsQuery, IReadOnlyList<EstimatePointDto>>
{
    public async ValueTask<IReadOnlyList<EstimatePointDto>> Handle(
        GetEstimatePointsQuery query,
        CancellationToken cancellationToken)
    {
        var points = await repository.ListByEstimateAsync(
            query.EstimateId,
            cancellationToken);

        return points.Select(mapper.ToDto).ToArray();
    }
}
