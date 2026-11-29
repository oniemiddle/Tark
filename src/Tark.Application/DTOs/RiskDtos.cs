namespace Tark.Application.DTOs;

public record RiskDto(Guid Id, Guid ProjectId, string Title, string? Description, DateTimeOffset CreatedAt);
public record RiskCreateDto(Guid ProjectId, string Title, string? Description);
public record RiskUpdateDto(string Title, string? Description);
