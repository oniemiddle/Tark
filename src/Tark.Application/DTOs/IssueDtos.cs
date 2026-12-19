using Tark.Domain.Enums;

namespace Tark.Application.DTOs;

public record IssueDto(
    Guid Id,
    Guid ProjectId,
    Guid? ParentId,
    Guid? StateId,
    Guid? TypeId,
    string Name,
    string? DescriptionJson,
    string? DescriptionHtml,
    string? DescriptionStripped,
    IssuePriority Priority,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    int SequenceId,
    double? Point,
    Guid? EstimatePointId,
    double SortOrder,
    bool IsCompleted,
    DateTimeOffset? CompletedAt,
    bool IsArchived,
    DateTimeOffset? ArchivedAt,
    bool IsDraft,
    string? ExternalSource,
    string? ExternalId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record IssueCreateDto(
    Guid ProjectId,
    Guid? ParentId,
    Guid? StateId,
    Guid? TypeId,
    string Name,
    string? DescriptionJson,
    string? DescriptionHtml,
    string? DescriptionStripped,
    IssuePriority Priority,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    Guid? EstimatePointId)
{
    public bool IsDraft { get; init; }
}

public record IssueUpdateDto(
    string Name,
    string? DescriptionJson,
    string? DescriptionHtml,
    string? DescriptionStripped,
    IssuePriority Priority,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    Guid? ParentId,
    Guid? StateId,
    Guid? TypeId,
    Guid? EstimatePointId,
    double? Point,
    double SortOrder)
{
    public bool PublishDraft { get; init; }
}

public record IssueLinkDto(
    Guid Id,
    Guid IssueId,
    string Title,
    string Url,
    DateTimeOffset CreatedAt);

public record IssueLinkCreateDto(
    Guid IssueId,
    string Title,
    string Url);

public record IssueBlockerDto(
    Guid BlockedById,
    int SequenceId,
    string Name,
    bool IsCompleted);

public record IssueRelationDto(
    Guid RelatedIssueId,
    IssueRelationType RelationType,
    int SequenceId,
    string Name,
    bool IsCompleted);

public sealed record IssueListItem(Guid Id, Guid ProjectId, int SequenceId,
    string Name, Guid? StateId, Guid? ParentId, IssuePriority Priority,
    DateOnly? TargetDate, bool IsCompleted, bool IsArchived);
