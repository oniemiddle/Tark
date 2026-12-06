using Tark.Domain.Enums;

namespace Tark.Application.DTOs;

public record StateDto(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    string Color,
    string Slug,
    double Sequence,
    StateGroup Group,
    bool IsTriage,
    bool IsDefault,
    DateTimeOffset CreatedAt);

public record StateCreateDto(
    Guid ProjectId,
    string Name,
    string Slug,
    string Color,
    double Sequence,
    StateGroup Group,
    bool IsTriage,
    bool IsDefault);

public record StateUpdateDto(
    string Name,
    string? Description,
    string Color,
    double Sequence,
    StateGroup Group,
    bool IsTriage,
    bool IsDefault);
