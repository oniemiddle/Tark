namespace Tark.Application.DTOs;

public record LabelDto(
    Guid Id,
    Guid WorkspaceId,
    Guid? ProjectId,
    Guid? ParentId,
    string Name,
    string? Description,
    string Color,
    double SortOrder,
    DateTimeOffset CreatedAt);

public record LabelCreateDto(
    Guid WorkspaceId,
    Guid? ProjectId,
    Guid? ParentId,
    string Name,
    string Color,
    string? Description,
    double SortOrder);

public record LabelUpdateDto(
    string Name,
    string? Description,
    string Color,
    double SortOrder);
