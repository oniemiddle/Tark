using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Planning;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CycleMapper
{
    public partial CycleDto ToDto(Cycle source);

    public Cycle ToEntity(CycleCreateDto source)
    {
        var cycle = new Cycle(
            source.ProjectId,
            source.Name,
            source.Description);
        cycle.SetDates(source.StartDate, source.EndDate);
        cycle.SetSortOrder(source.SortOrder);
        return cycle;
    }
}
