using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Cycles;

public sealed record GetCycleQuery(Guid CycleId)
    : IRequest<CycleDto?>;

public sealed class GetCycleHandler(
    ICycleRepository repository,
    CycleMapper mapper)
    : IRequestHandler<GetCycleQuery, CycleDto?>
{
    public async ValueTask<CycleDto?> Handle(
        GetCycleQuery query,
        CancellationToken cancellationToken)
    {
        var cycle = await repository.GetByIdAsync(
            query.CycleId,
            cancellationToken);

        return cycle is null ? null : mapper.ToDto(cycle);
    }
}
