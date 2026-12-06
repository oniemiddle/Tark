using Tark.Domain.Enums;

namespace Tark.Application.DTOs;

public record ModuleDto(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    ModuleStatus Status,
    double SortOrder,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record ModuleCreateDto(
    Guid ProjectId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    ModuleStatus Status,
    double SortOrder);

public record ModuleUpdateDto(
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    ModuleStatus Status,
    double SortOrder);

public record ModuleLinkDto(
    Guid Id,
    Guid ModuleId,
    string Title,
    string Url,
    DateTimeOffset CreatedAt);

public record ModuleLinkCreateDto(
    Guid ModuleId,
    string Title,
    string Url);
