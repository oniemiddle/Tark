using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Modules;

public sealed record CreateModuleCommand(ModuleCreateDto Module)
    : IRequest<ModuleDto>;

public sealed class CreateModuleHandler(
    IModuleRepository repository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    ModuleMapper mapper)
    : IRequestHandler<CreateModuleCommand, ModuleDto>
{
    public async ValueTask<ModuleDto> Handle(
        CreateModuleCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Module;

        if (await projectRepository.GetByIdAsync(
                dto.ProjectId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Project was not found.");
        }

        var module = mapper.ToEntity(dto);
        await repository.AddAsync(module, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Module creation failed.");

        return mapper.ToDto(module);
    }
}
