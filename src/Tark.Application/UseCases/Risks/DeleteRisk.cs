using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Risks;

public sealed record DeleteRiskCommand(Guid RiskId)
    : IRequest<bool>;

public sealed class DeleteRiskHandler(
    IRiskRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRiskCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteRiskCommand command,
        CancellationToken cancellationToken)
    {
        var risk = await repository.GetByIdAsync(
            command.RiskId,
            cancellationToken);
        if (risk is null)
            return false;

        await repository.DeleteAsync(risk, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
