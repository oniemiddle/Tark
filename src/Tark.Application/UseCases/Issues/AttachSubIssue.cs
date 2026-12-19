using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record AttachSubIssueCommand(Guid ParentId, Guid ChildId) : IRequest<bool>;

public sealed class InvalidSubIssueException() : InvalidOperationException(
    "The selected work item cannot be attached to this parent.");

public sealed class AttachSubIssueHandler(IIssueRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<AttachSubIssueCommand, bool>
{
    public async ValueTask<bool> Handle(AttachSubIssueCommand command, CancellationToken token)
    {
        var parent = await repository.GetByIdAsync(command.ParentId, token);
        var child = await repository.GetByIdAsync(command.ChildId, token);
        // Never silently move a child from another parent, even if the picker is stale.
        if (parent is null || child is null || parent.ProjectId != child.ProjectId
            || parent.IsDraft || child.IsDraft || child.IsArchived || child.ParentId.HasValue)
            throw new InvalidSubIssueException();

        var visited = new HashSet<Guid> { child.Id };
        var current = parent;
        while (true)
        {
            if (!visited.Add(current.Id))
                throw new InvalidSubIssueException();
            if (current.ParentId is not { } next)
                break;
            current = await repository.GetByIdAsync(next, token) ?? throw new InvalidSubIssueException();
        }

        child.SetParent(parent.Id);
        await repository.UpdateAsync(child, token);
        await unitOfWork.SaveChangesAsync(token);
        return true;
    }
}
