using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;
using Tark.Domain.Entities;

namespace Tark.Application.UseCases.Phases
{
    public sealed record DeletePhaseCommand(Guid PhaseId) : IRequest<bool>;

    public sealed class DeletePhaseHandler(IPhaseRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeletePhaseCommand, bool>
    {
        public async ValueTask<bool> Handle(DeletePhaseCommand command, CancellationToken cancellationToken)
        {
            var phase = await repository.GetByIdAsync(command.PhaseId);
            if (phase is null)
                return false;

            await repository.DeleteAsync(phase);
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
