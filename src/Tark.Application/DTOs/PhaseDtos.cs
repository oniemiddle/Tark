namespace Tark.Application.DTOs;

public record PhaseDto(Guid Id, Guid MilestoneId, string Name, string? Description, TimeSpan? PlannedEffort, DateTimeOffset CreatedAt);

/// <summary>
/// A null milestone selects the project's system-generated default milestone,
/// allowing the user to manage phases without managing milestones.
/// </summary>
public record PhaseCreateDto(Guid ProjectId, string Name, Guid? MilestoneId, string? Description, TimeSpan? PlannedEffort);

public record PhaseUpdateDto(string Name, Guid? MilestoneId, string? Description, TimeSpan? PlannedEffort);
