using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Milestones
{
    public sealed record CreateMilestoneCommand(MilestoneCreateDto Milestone) : IRequest<MilestoneDto>;

    public sealed class CreateMilestoneHandler(IMilestoneRepository repository, IUnitOfWork unitOfWork, MilestoneMapper mapper)
        : IRequestHandler<CreateMilestoneCommand, MilestoneDto>
    {
        public async ValueTask<MilestoneDto> Handle(CreateMilestoneCommand command, CancellationToken cancellationToken)
        {
            var milestone = mapper.ToEntity(command.Milestone);
            await repository.AddAsync(milestone);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException("Milestone creation failed.");

            return mapper.ToDto(milestone);
        }
    }
}
