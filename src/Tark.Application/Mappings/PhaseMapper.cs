using Riok.Mapperly.Abstractions;
using Tark.Application.DTOs;
using Tark.Domain.Entities;

namespace Tark.Application.Mappings;

[Mapper]
public partial class PhaseMapper
{
    [MapperIgnoreSource(nameof(Phase.IsSystemGenerated))]
    public partial PhaseDto ToDto(Phase source);

    public Phase ToEntity(PhaseCreateDto source, Guid milestoneId)
    {
        var entity = MapToEntity(new PhaseMappingSource(
            source.Name,
            milestoneId,
            source.Description,
            source.PlannedEffort));
        entity.SetPlannedEffort(source.PlannedEffort);
        return entity;
    }

    [MapperIgnoreTarget(nameof(Phase.Id))]
    [MapperIgnoreTarget(nameof(Phase.PlannedEffort))]
    [MapperIgnoreTarget(nameof(Phase.IsSystemGenerated))]
    [MapperIgnoreTarget(nameof(Phase.CreatedAt))]
    [MapperIgnoreSource(nameof(PhaseMappingSource.PlannedEffort))]
    private partial Phase MapToEntity(PhaseMappingSource source);

    private sealed record PhaseMappingSource(
        string Name,
        Guid MilestoneId,
        string? Description,
        TimeSpan? PlannedEffort);
}
