using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.UseCases.Issues;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record AddIssueBlockerCommand(
    Guid IssueId,
    Guid BlockedById) : IRequest<bool>;

public sealed class AddIssueBlockerHandler(
    IIssueRepository repository,
    IRepository<IssueBlocker> blockerRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddIssueBlockerCommand, bool>
{
    public async ValueTask<bool> Handle(
        AddIssueBlockerCommand command,
        CancellationToken cancellationToken)
    {
        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        var blockedBy = await repository.GetByIdAsync(
            command.BlockedById,
            cancellationToken);

        if (issue is null || blockedBy is null)
            return false;

        if (issue.Id == blockedBy.Id)
            throw new InvalidOperationException(
                "An issue cannot block itself.");

        if (issue.ProjectId != blockedBy.ProjectId)
            throw new InvalidOperationException(
                "Blocking issues must belong to the same project.");

        var existing = await blockerRepository.FirstOrDefaultAsync(
            blocker => blocker.BlockId == issue.Id &&
                blocker.BlockedById == blockedBy.Id,
            cancellationToken);

        if (existing is not null)
            return true;

        var graph = await repository.GetProjectDependencyGraphAsync(
            issue.ProjectId,
            cancellationToken);

        if (WouldCreateCycle(issue.Id, blockedBy.Id, graph))
        {
            throw new InvalidOperationException(
                "Adding this blocker would create a cycle.");
        }

        await blockerRepository.AddAsync(
            new IssueBlocker(issue.Id, blockedBy.Id),
            cancellationToken);

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }

    private static bool WouldCreateCycle(
        Guid issueId,
        Guid blockedById,
        IReadOnlyList<IssueDependencyGraphNode> graph)
    {
        var blockersByIssue = graph.ToDictionary(
            node => node.IssueId,
            node => node.BlockedByIds);
        var pending = new Stack<Guid>();
        var visited = new HashSet<Guid>();
        pending.Push(blockedById);

        while (pending.TryPop(out var currentId))
        {
            if (currentId == issueId)
                return true;

            if (!visited.Add(currentId) ||
                !blockersByIssue.TryGetValue(
                    currentId, out var blockers))
            {
                continue;
            }

            foreach (var blockerId in blockers)
                pending.Push(blockerId);
        }

        return false;
    }
}
