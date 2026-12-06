using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Cycles;

public sealed record GetCyclesQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<CycleDto>>;

public sealed class GetCyclesHandler(
    ICycleRepository repository,
    CycleMapper mapper)
    : IRequestHandler<GetCyclesQuery, IReadOnlyList<CycleDto>>
{
    public async ValueTask<IReadOnlyList<CycleDto>> Handle(
        GetCyclesQuery query,
        CancellationToken cancellationToken)
    {
        var cycles = await repository.ListByProjectAsync(
            query.ProjectId,
            cancellationToken);

        return cycles.Select(mapper.ToDto).ToArray();
    }
}
