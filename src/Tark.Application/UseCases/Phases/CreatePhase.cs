using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;
using Tark.Domain.Entities;

namespace Tark.Application.UseCases.Phases
{
    public sealed record CreatePhaseCommand(PhaseCreateDto Phase) : IRequest<PhaseDto>;

    public sealed class CreatePhaseHandler(
        IPhaseRepository repository,
        IMilestoneRepository milestoneRepository,
        IUnitOfWork unitOfWork,
        PhaseMapper mapper)
        : IRequestHandler<CreatePhaseCommand, PhaseDto>
    {
        public async ValueTask<PhaseDto> Handle(CreatePhaseCommand command, CancellationToken cancellationToken)
        {
            var dto = command.Phase;
            Milestone milestone;
            if (dto.MilestoneId.HasValue)
            {
                milestone = await milestoneRepository.GetByIdAsync(dto.MilestoneId.Value)
                    ?? throw new InvalidOperationException("Milestone was not found or is not user-managed.");

                if (milestone.ProjectId != dto.ProjectId)
                    throw new InvalidOperationException("Milestone does not belong to the specified project.");
            }
            else
            {
                var defaultMilestone = await milestoneRepository.GetSystemDefaultForProjectAsync(dto.ProjectId);
                if (defaultMilestone is null)
                {
                    milestone = Milestone.CreateSystemDefault(dto.ProjectId);
                    await milestoneRepository.AddAsync(milestone);
                }
                else
                {
                    milestone = defaultMilestone;
                }
            }

            var phase = mapper.ToEntity(dto, milestone.Id);
            await repository.AddAsync(phase);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException("Phase creation failed.");

            return mapper.ToDto(phase);
        }
    }
}
