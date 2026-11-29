using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Milestones
{
    public sealed record GetMilestonesQuery : IRequest<IEnumerable<MilestoneDto>>;

    public sealed class GetMilestonesHandler(IMilestoneRepository repository, MilestoneMapper mapper)
        : IRequestHandler<GetMilestonesQuery, IEnumerable<MilestoneDto>>
    {
        public async ValueTask<IEnumerable<MilestoneDto>> Handle(GetMilestonesQuery query, CancellationToken cancellationToken)
        {
            var milestones = await repository.GetAllAsync();
            return milestones.Select(mapper.ToDto).ToArray();
        }
    }
}
