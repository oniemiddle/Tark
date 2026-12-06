using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Modules;

public sealed record AddModuleLinkCommand(ModuleLinkCreateDto ModuleLink)
    : IRequest<ModuleLinkDto>;

public sealed class AddModuleLinkHandler(
    IModuleRepository moduleRepository,
    IRepository<Domain.Entities.Planning.ModuleLink> linkRepository,
    IUnitOfWork unitOfWork,
    ModuleLinkMapper mapper)
    : IRequestHandler<AddModuleLinkCommand, ModuleLinkDto>
{
    public async ValueTask<ModuleLinkDto> Handle(
        AddModuleLinkCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.ModuleLink;

        _ = await moduleRepository.GetByIdAsync(
            dto.ModuleId,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "Module was not found.");

        var link = mapper.ToEntity(dto);
        await linkRepository.AddAsync(link, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Module link creation failed.");

        return mapper.ToDto(link);
    }
}
