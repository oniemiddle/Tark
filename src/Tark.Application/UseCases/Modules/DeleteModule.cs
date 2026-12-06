using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Modules;

public sealed record DeleteModuleCommand(Guid ModuleId)
    : IRequest<bool>;

public sealed class DeleteModuleHandler(
    IModuleRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteModuleCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteModuleCommand command,
        CancellationToken cancellationToken)
    {
        var module = await repository.GetByIdAsync(
            command.ModuleId,
            cancellationToken);
        if (module is null)
            return false;

        await repository.RemoveAllIssuesAsync(
            module.Id,
            cancellationToken);
        await repository.RemoveAllLinksAsync(
            module.Id,
            cancellationToken);

        await repository.DeleteAsync(module, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
