namespace Tark.Application.DTOs;

public record IssueDto(Guid Id, Guid ProjectId, string Title, string? Description, DateTimeOffset CreatedAt);
public record IssueCreateDto(Guid ProjectId, string Title, string? Description);
public record IssueUpdateDto(string Title, string? Description);
