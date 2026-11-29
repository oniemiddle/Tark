using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Milestones
{
    public sealed record DeleteMilestoneCommand(Guid MilestoneId) : IRequest<bool>;

    public sealed class DeleteMilestoneHandler(IMilestoneRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteMilestoneCommand, bool>
    {
        public async ValueTask<bool> Handle(DeleteMilestoneCommand command, CancellationToken cancellationToken)
        {
            var milestone = await repository.GetByIdAsync(command.MilestoneId);
            if (milestone is null)
                return false;

            await repository.DeleteAsync(milestone);
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
