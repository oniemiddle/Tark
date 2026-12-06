using Tark.Domain.Enums;

namespace Tark.Application.DTOs;

public record EstimateDto(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    EstimateType Type,
    DateTimeOffset? LastUsedAt,
    DateTimeOffset CreatedAt);

public record EstimateCreateDto(
    Guid ProjectId,
    string Name,
    EstimateType Type,
    string? Description);

public record EstimateUpdateDto(
    string Name,
    string? Description,
    EstimateType Type);
