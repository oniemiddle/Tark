namespace Tark.Application.DTOs;

public record IssueTypeDto(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    string? LogoPropsJson,
    bool IsActive,
    DateTimeOffset CreatedAt);

public record IssueTypeCreateDto(
    Guid ProjectId,
    string Name,
    string? Description,
    string? LogoPropsJson);

public record IssueTypeUpdateDto(
    string Name,
    string? Description,
    string? LogoPropsJson,
    bool IsActive);
