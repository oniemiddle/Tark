using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks;

public sealed record GetRisksQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<RiskDto>>;

public sealed class GetRisksHandler(
    IRiskRepository repository,
    RiskMapper mapper)
    : IRequestHandler<GetRisksQuery, IReadOnlyList<RiskDto>>
{
    public async ValueTask<IReadOnlyList<RiskDto>> Handle(
        GetRisksQuery query,
        CancellationToken cancellationToken)
    {
        var risks = await repository.ListByProjectAsync(
            query.ProjectId,
            cancellationToken);

        return risks.Select(mapper.ToDto).ToArray();
    }
}
