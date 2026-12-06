namespace Tark.Application.DTOs;

public record EstimatePointDto(
    Guid Id,
    Guid EstimateId,
    int Key,
    string? Description,
    double Value,
    DateTimeOffset CreatedAt);

public record EstimatePointCreateDto(
    Guid EstimateId,
    int Key,
    double Value,
    string? Description);

public record EstimatePointUpdateDto(
    string? Description,
    double Value);
