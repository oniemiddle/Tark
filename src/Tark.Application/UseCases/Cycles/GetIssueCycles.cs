using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Cycles;

public sealed record GetIssueCyclesQuery(Guid IssueId)
    : IRequest<IReadOnlyList<CycleDto>>;

public sealed class GetIssueCyclesHandler(
    ICycleRepository repository,
    CycleMapper mapper)
    : IRequestHandler<GetIssueCyclesQuery, IReadOnlyList<CycleDto>>
{
    public async ValueTask<IReadOnlyList<CycleDto>> Handle(
        GetIssueCyclesQuery query,
        CancellationToken cancellationToken)
    {
        var cycles = await repository.ListByIssueAsync(
            query.IssueId,
            cancellationToken);

        return cycles.Select(mapper.ToDto).ToArray();
    }
}
