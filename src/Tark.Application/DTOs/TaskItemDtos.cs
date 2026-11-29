namespace Tark.Application.DTOs;

public record TaskItemDto(Guid Id, Guid PhaseId, string Name, string? Description, DateTimeOffset? PlannedStart, DateTimeOffset? PlannedEnd, DateTimeOffset? ActualStart, DateTimeOffset? ActualCompletion, IReadOnlyCollection<Guid> PredecessorIds, int SubTaskCount, int CompletedSubTaskCount, DateTimeOffset CreatedAt);

/// <summary>
/// Selects one of the supported hierarchy modes:
/// neither ID uses system defaults, PhaseId alone manages phases under the
/// hidden default milestone, and both IDs manage milestones and phases.
/// </summary>
public record TaskItemCreateDto(Guid ProjectId, Guid? MilestoneId, Guid? PhaseId, string Name, string? Description);

public record TaskItemUpdateDto(string Name, string? Description, DateTimeOffset? PlannedStart, DateTimeOffset? PlannedEnd);
