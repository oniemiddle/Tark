using Riok.Mapperly.Abstractions;
using Tark.Application.DTOs;
using Tark.Domain.Entities;

namespace Tark.Application.Mappings;

[Mapper]
public partial class TaskItemMapper
{
    [MapperIgnoreSource(nameof(TaskItem.PlannedPeriod))]
    public partial TaskItemDto ToDto(TaskItem source);

    public TaskItem ToEntity(TaskItemCreateDto source, Guid phaseId) =>
        MapToEntity(new TaskItemMappingSource(phaseId, source.Name, source.Description));

    [MapperIgnoreTarget(nameof(TaskItem.Id))]
    [MapperIgnoreTarget(nameof(TaskItem.PlannedStart))]
    [MapperIgnoreTarget(nameof(TaskItem.PlannedEnd))]
    [MapperIgnoreTarget(nameof(TaskItem.ActualStart))]
    [MapperIgnoreTarget(nameof(TaskItem.ActualCompletion))]
    [MapperIgnoreTarget(nameof(TaskItem.PredecessorIds))]
    [MapperIgnoreTarget(nameof(TaskItem.SubTaskCount))]
    [MapperIgnoreTarget(nameof(TaskItem.CompletedSubTaskCount))]
    [MapperIgnoreTarget(nameof(TaskItem.CreatedAt))]
    private partial TaskItem MapToEntity(TaskItemMappingSource source);

    private sealed record TaskItemMappingSource(Guid PhaseId, string Name, string? Description);
}
