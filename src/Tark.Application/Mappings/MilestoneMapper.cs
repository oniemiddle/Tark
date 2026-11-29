using Riok.Mapperly.Abstractions;
using Tark.Application.DTOs;
using Tark.Domain.Entities;

namespace Tark.Application.Mappings;

[Mapper]
public partial class MilestoneMapper
{
    [MapperIgnoreSource(nameof(Milestone.IsSystemGenerated))]
    public partial MilestoneDto ToDto(Milestone source);

    public Milestone ToEntity(MilestoneCreateDto source)
    {
        var entity = MapToEntity(source);
        entity.SetDeadline(source.Deadline);
        return entity;
    }

    [MapperIgnoreTarget(nameof(Milestone.Id))]
    [MapperIgnoreTarget(nameof(Milestone.Deadline))]
    [MapperIgnoreTarget(nameof(Milestone.CreatedAt))]
    [MapperIgnoreTarget(nameof(Milestone.IsSystemGenerated))]
    [MapperIgnoreSource(nameof(MilestoneCreateDto.Deadline))]
    private partial Milestone MapToEntity(MilestoneCreateDto source);
}
