using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Milestones
{
    public sealed record GetMilestoneQuery(Guid MilestoneId) : IRequest<MilestoneDto?>;

    public sealed class GetMilestoneHandler(IMilestoneRepository repository, MilestoneMapper mapper)
        : IRequestHandler<GetMilestoneQuery, MilestoneDto?>
    {
        public async ValueTask<MilestoneDto?> Handle(GetMilestoneQuery query, CancellationToken cancellationToken)
        {
            var milestone = await repository.GetByIdAsync(query.MilestoneId);
            return milestone is null ? null : mapper.ToDto(milestone);
        }
    }
}
