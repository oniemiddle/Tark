namespace Tark.Application.UseCases.Issues;

public sealed record IssueDependencyGraphNode(
    Guid IssueId,
    IReadOnlyCollection<Guid> BlockedByIds);
