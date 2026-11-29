using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks
{
    public sealed record GetRiskQuery(Guid RiskId) : IRequest<RiskDto?>;

    public sealed class GetRiskHandler(IRiskRepository repository, RiskMapper mapper)
        : IRequestHandler<GetRiskQuery, RiskDto?>
    {
        public async ValueTask<RiskDto?> Handle(GetRiskQuery query, CancellationToken cancellationToken)
        {
            var risk = await repository.GetByIdAsync(query.RiskId);
            return risk is null ? null : mapper.ToDto(risk);
        }
    }
}
