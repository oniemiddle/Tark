using Mediator;
using Tark.Application.DTOs;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks
{
    public sealed record UpdateRiskCommand(Guid RiskId, RiskUpdateDto Risk) : IRequest<bool>;

    public sealed class UpdateRiskHandler(IRiskRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateRiskCommand, bool>
    {
        public async ValueTask<bool> Handle(UpdateRiskCommand command, CancellationToken cancellationToken)
        {
            var risk = await repository.GetByIdAsync(command.RiskId);
            if (risk is null)
                return false;

            risk.Rename(command.Risk.Title);
            risk.UpdateDescription(command.Risk.Description);
            await repository.UpdateAsync(risk);

            return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
