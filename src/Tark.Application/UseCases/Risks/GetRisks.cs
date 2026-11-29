using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks
{
    public sealed record GetRisksQuery : IRequest<IEnumerable<RiskDto>>;

    public sealed class GetRisksHandler(IRiskRepository repository, RiskMapper mapper)
        : IRequestHandler<GetRisksQuery, IEnumerable<RiskDto>>
    {
        public async ValueTask<IEnumerable<RiskDto>> Handle(GetRisksQuery query, CancellationToken cancellationToken)
        {
            var risks = await repository.GetAllAsync();
            return risks.Select(mapper.ToDto).ToArray();
        }
    }
}
