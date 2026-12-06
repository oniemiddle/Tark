using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class StateMapper
{
    public partial StateDto ToDto(State source);

    public State ToEntity(StateCreateDto source)
    {
        return new State(
            source.ProjectId,
            source.Name,
            source.Slug,
            source.Color,
            source.Sequence,
            source.Group,
            source.IsTriage,
            source.IsDefault);
    }
}
