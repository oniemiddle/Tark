using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Modules;

public sealed record UpdateModuleCommand(
    Guid ModuleId,
    ModuleUpdateDto Module) : IRequest<bool>;

public sealed class UpdateModuleHandler(
    IModuleRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateModuleCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateModuleCommand command,
        CancellationToken cancellationToken)
    {
        var module = await repository.GetByIdAsync(
            command.ModuleId,
            cancellationToken);
        if (module is null)
            return false;

        var dto = command.Module;
        module.Rename(dto.Name);
        module.UpdateDescription(dto.Description);
        module.SetDates(dto.StartDate, dto.TargetDate);
        module.SetStatus(dto.Status);
        module.SetSortOrder(dto.SortOrder);

        await repository.UpdateAsync(module, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
