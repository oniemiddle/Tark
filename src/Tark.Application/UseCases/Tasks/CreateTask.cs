using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;
using Tark.Domain.Entities;

namespace Tark.Application.UseCases.Tasks
{
    public sealed record CreateTaskCommand(TaskItemCreateDto Task)
        : IRequest<TaskItemDto>;

    public sealed class CreateTaskHandler(
        ITaskItemRepository taskRepository,
        IPhaseRepository phaseRepository,
        IMilestoneRepository milestoneRepository,
        IUnitOfWork unitOfWork,
        TaskItemMapper mapper)
        : IRequestHandler<CreateTaskCommand, TaskItemDto>
    {
        public async ValueTask<TaskItemDto> Handle(
            CreateTaskCommand command,
            CancellationToken cancellationToken)
        {
            var dto = command.Task;
            if (dto.MilestoneId.HasValue && !dto.PhaseId.HasValue)
            {
                throw new InvalidOperationException(
                    "Managing a milestone requires selecting a phase.");
            }

            Phase phase;
            if (dto.PhaseId.HasValue)
            {
                phase = await phaseRepository.GetForTaskItemAsync(dto.PhaseId.Value)
                    ?? throw new InvalidOperationException("Phase was not found.");

                var phaseMilestone = await milestoneRepository
                    .GetForPhaseAsync(phase.MilestoneId)
                    ?? throw new InvalidOperationException(
                        "The phase has no associated milestone.");

                if (phaseMilestone.ProjectId != dto.ProjectId)
                {
                    throw new InvalidOperationException(
                        "Phase does not belong to the specified project.");
                }

                if (dto.MilestoneId.HasValue)
                {
                    if (phase.IsSystemGenerated)
                    {
                        throw new InvalidOperationException(
                            "A system-generated phase cannot be selected in managed mode.");
                    }

                    var milestone = await milestoneRepository.GetByIdAsync(
                        dto.MilestoneId.Value)
                        ?? throw new InvalidOperationException(
                            "Milestone was not found or is not user-managed.");

                    if (milestone.ProjectId != dto.ProjectId ||
                        phase.MilestoneId != milestone.Id)
                    {
                        throw new InvalidOperationException(
                            "Phase and milestone do not belong to the specified project hierarchy.");
                    }
                }
                else if (!phaseMilestone.IsSystemGenerated || phase.IsSystemGenerated)
                {
                    throw new InvalidOperationException(
                        "Select a user-managed phase under the hidden default milestone, or select both managed entities.");
                }
            }
            else
            {
                var defaultMilestone = await milestoneRepository
                    .GetSystemDefaultForProjectAsync(dto.ProjectId);
                if (defaultMilestone is null)
                {
                    defaultMilestone = Milestone.CreateSystemDefault(dto.ProjectId);
                    await milestoneRepository.AddAsync(defaultMilestone);
                }

                var defaultPhase = await phaseRepository
                    .GetSystemDefaultForMilestoneAsync(defaultMilestone.Id);
                if (defaultPhase is null)
                {
                    phase = Phase.CreateSystemDefault(defaultMilestone.Id);
                    await phaseRepository.AddAsync(phase);
                }
                else
                {
                    phase = defaultPhase;
                }
            }

            var taskItem = mapper.ToEntity(dto, phase.Id);
            await taskRepository.AddAsync(taskItem);

            var result = await unitOfWork.SaveChangesAsync(cancellationToken);
            if (result <= 0)
                throw new InvalidOperationException("Task creation failed.");

            return mapper.ToDto(taskItem);
        }
    }
}
