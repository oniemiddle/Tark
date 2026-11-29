using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Milestones
{
    public sealed record UpdateMilestoneCommand(Guid MilestoneId, MilestoneUpdateDto Milestone) : IRequest<bool>;

    public sealed class UpdateMilestoneHandler(IMilestoneRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateMilestoneCommand, bool>
    {
        public async ValueTask<bool> Handle(UpdateMilestoneCommand command, CancellationToken cancellationToken)
        {
            var milestone = await repository.GetByIdAsync(command.MilestoneId);
            if (milestone is null)
                return false;

            milestone.Rename(command.Milestone.Name);
            milestone.UpdateDescription(command.Milestone.Description);
            milestone.SetDeadline(command.Milestone.Deadline);
            await repository.UpdateAsync(milestone);

            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
