using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;
using Tark.Domain.Entities;

namespace Tark.Application.UseCases.Phases
{
    public sealed record GetPhaseQuery(Guid PhaseId) : IRequest<PhaseDto?>;

    public sealed class GetPhaseHandler(IPhaseRepository repository, PhaseMapper mapper)
        : IRequestHandler<GetPhaseQuery, PhaseDto?>
    {
        public async ValueTask<PhaseDto?> Handle(GetPhaseQuery query, CancellationToken cancellationToken)
        {
            var phase = await repository.GetByIdAsync(query.PhaseId);
            return phase is null ? null : mapper.ToDto(phase);
        }
    }
}
