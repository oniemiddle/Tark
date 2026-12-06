using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Estimates;

public sealed record GetEstimateQuery(Guid EstimateId)
    : IRequest<EstimateDto?>;

public sealed class GetEstimateHandler(
    IEstimateRepository repository,
    EstimateMapper mapper)
    : IRequestHandler<GetEstimateQuery, EstimateDto?>
{
    public async ValueTask<EstimateDto?> Handle(
        GetEstimateQuery query,
        CancellationToken cancellationToken)
    {
        var estimate = await repository.GetByIdAsync(
            query.EstimateId,
            cancellationToken);

        return estimate is null ? null : mapper.ToDto(estimate);
    }
}
