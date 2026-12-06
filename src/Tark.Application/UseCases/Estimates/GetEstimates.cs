using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Estimates;

public sealed record GetEstimatesQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<EstimateDto>>;

public sealed class GetEstimatesHandler(
    IEstimateRepository repository,
    EstimateMapper mapper)
    : IRequestHandler<GetEstimatesQuery, IReadOnlyList<EstimateDto>>
{
    public async ValueTask<IReadOnlyList<EstimateDto>> Handle(
        GetEstimatesQuery query,
        CancellationToken cancellationToken)
    {
        var estimates = await repository.ListByProjectAsync(
            query.ProjectId,
            cancellationToken);

        return estimates.Select(mapper.ToDto).ToArray();
    }
}
