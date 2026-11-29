using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;
using Tark.Domain.Entities;

namespace Tark.Application.UseCases.Phases
{
    public sealed record UpdatePhaseCommand(Guid PhaseId, PhaseUpdateDto Phase) : IRequest<bool>;

    public sealed class UpdatePhaseHandler(
        IPhaseRepository repository,
        IMilestoneRepository milestoneRepository,
        IUnitOfWork unitOfWork)
        : IRequestHandler<UpdatePhaseCommand, bool>
    {
        public async ValueTask<bool> Handle(UpdatePhaseCommand command, CancellationToken cancellationToken)
        {
            var phase = await repository.GetByIdAsync(command.PhaseId);
            if (phase is null)
                return false;

            var dto = command.Phase;
            if (dto.MilestoneId.HasValue)
            {
                var currentMilestone = await milestoneRepository.GetForPhaseAsync(phase.MilestoneId);
                var targetMilestone = await milestoneRepository.GetForPhaseAsync(dto.MilestoneId.Value);
                if (currentMilestone is null || targetMilestone is null ||
                    currentMilestone.ProjectId != targetMilestone.ProjectId)
                {
                    return false;
                }

                phase.AssignToMilestone(dto.MilestoneId.Value);
            }

            phase.Rename(dto.Name);
            phase.UpdateDescription(dto.Description);
            phase.SetPlannedEffort(dto.PlannedEffort);
            await repository.UpdateAsync(phase);

            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
