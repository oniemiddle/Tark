using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ModuleMapper
{
    public partial ModuleDto ToDto(Module source);

    public Module ToEntity(ModuleCreateDto source)
    {
        var module = new Module(
            source.ProjectId,
            source.Name,
            source.Description);
        module.SetDates(source.StartDate, source.TargetDate);
        module.SetStatus(source.Status);
        module.SetSortOrder(source.SortOrder);
        return module;
    }
}
