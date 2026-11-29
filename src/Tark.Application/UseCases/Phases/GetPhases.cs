using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;
using Tark.Domain.Entities;

namespace Tark.Application.UseCases.Phases
{
    public sealed record GetPhasesQuery : IRequest<IEnumerable<PhaseDto>>;

    public sealed class GetPhasesHandler(IPhaseRepository repository, PhaseMapper mapper)
        : IRequestHandler<GetPhasesQuery, IEnumerable<PhaseDto>>
    {
        public async ValueTask<IEnumerable<PhaseDto>> Handle(GetPhasesQuery query, CancellationToken cancellationToken)
        {
            var phases = await repository.GetAllAsync();
            return phases.Select(mapper.ToDto).ToArray();
        }
    }
}
