namespace Tark.Application.DTOs;

public record WorkspaceDto(
    Guid Id,
    string Name,
    string Slug,
    string? Logo,
    string? Timezone,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record WorkspaceCreateDto(
    string Name,
    string Slug,
    string? Logo,
    string? Timezone);

public record WorkspaceUpdateDto(
    string Name,
    string Slug,
    string? Logo,
    string? Timezone);
