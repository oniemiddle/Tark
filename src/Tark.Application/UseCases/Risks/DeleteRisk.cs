using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks
{
    public sealed record DeleteRiskCommand(Guid RiskId) : IRequest<bool>;

    public sealed class DeleteRiskHandler(IRiskRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteRiskCommand, bool>
    {
        public async ValueTask<bool> Handle(DeleteRiskCommand command, CancellationToken cancellationToken)
        {
            var risk = await repository.GetByIdAsync(command.RiskId);
            if (risk is null)
                return false;

            await repository.DeleteAsync(risk);
            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
