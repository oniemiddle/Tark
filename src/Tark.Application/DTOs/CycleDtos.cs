namespace Tark.Application.DTOs;

public record CycleDto(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    double SortOrder,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record CycleCreateDto(
    Guid ProjectId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    double SortOrder);

public record CycleUpdateDto(
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    double SortOrder);
