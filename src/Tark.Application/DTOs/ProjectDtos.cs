namespace Tark.Application.DTOs;

public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    DateTimeOffset? Deadline,
    TimeSpan? PlannedEffort,
    bool IsCompleted,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt
);

public record ProjectCreateDto(
    string Name,
    string? Description,
    DateTimeOffset? Deadline,
    TimeSpan? PlannedEffort
);

public record ProjectUpdateDto(
    string Name,
    string? Description,
    DateTimeOffset? Deadline,
    TimeSpan? PlannedEffort
);
