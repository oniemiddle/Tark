namespace Tark.Application.UseCases.Tasks;

public sealed record TaskDependencyGraphNode(
    Guid TaskItemId,
    IReadOnlyCollection<Guid> PredecessorIds);
