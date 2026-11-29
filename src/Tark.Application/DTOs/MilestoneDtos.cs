namespace Tark.Application.DTOs;

public record MilestoneDto(Guid Id, Guid ProjectId, string Name, string? Description, DateTimeOffset? Deadline, DateTimeOffset CreatedAt);
public record MilestoneCreateDto(Guid ProjectId, string Name, string? Description, DateTimeOffset? Deadline);
public record MilestoneUpdateDto(string Name, string? Description, DateTimeOffset? Deadline);
