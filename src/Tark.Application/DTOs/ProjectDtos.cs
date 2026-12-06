namespace Tark.Application.DTOs;

public record ProjectDto(
    Guid Id,
    Guid WorkspaceId,
    string Name,
    string? Description,
    string Identifier,
    string? Emoji,
    string? CoverImage,
    Guid? EstimateId,
    Guid? DefaultStateId,
    string? Timezone,
    bool IsArchived,
    DateTimeOffset? ArchivedAt,
    bool IsTimeTrackingEnabled,
    bool IsIssueTypeEnabled,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record ProjectCreateDto(
    Guid WorkspaceId,
    string Name,
    string Identifier,
    string? Description,
    string? Emoji,
    string? CoverImage,
    string? Timezone);

public record ProjectUpdateDto(
    string Name,
    string Identifier,
    string? Description,
    string? Emoji,
    string? CoverImage,
    string? Timezone,
    Guid? EstimateId,
    Guid? DefaultStateId,
    bool IsTimeTrackingEnabled,
    bool IsIssueTypeEnabled);
