using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ModuleLinkMapper
{
    public partial ModuleLinkDto ToDto(ModuleLink source);

    public ModuleLink ToEntity(ModuleLinkCreateDto source)
    {
        return new ModuleLink(
            source.ModuleId,
            source.Title,
            source.Url);
    }
}
