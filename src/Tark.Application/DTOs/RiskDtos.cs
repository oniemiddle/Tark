using Tark.Domain.Enums;

namespace Tark.Application.DTOs;

public record RiskDto(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    RiskProbability Probability,
    RiskImpact Impact,
    RiskSeverity Severity,
    RiskStatus Status,
    string? Mitigation,
    DateOnly? DueDate,
    Guid? IssueId,
    Guid? ModuleId,
    Guid? CycleId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record RiskCreateDto(
    Guid ProjectId,
    string Name,
    string? Description,
    RiskProbability Probability,
    RiskImpact Impact,
    RiskSeverity Severity,
    RiskStatus Status,
    string? Mitigation,
    DateOnly? DueDate,
    Guid? IssueId,
    Guid? ModuleId,
    Guid? CycleId);

public record RiskUpdateDto(
    string Name,
    string? Description,
    RiskProbability Probability,
    RiskImpact Impact,
    RiskSeverity Severity,
    RiskStatus Status,
    string? Mitigation,
    DateOnly? DueDate,
    Guid? IssueId,
    Guid? ModuleId,
    Guid? CycleId);
