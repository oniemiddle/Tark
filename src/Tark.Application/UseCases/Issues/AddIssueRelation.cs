using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record AddIssueRelationCommand(
    Guid IssueId,
    Guid RelatedIssueId,
    IssueRelationType RelationType) : IRequest<bool>;

public sealed class AddIssueRelationHandler(
    IIssueRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddIssueRelationCommand, bool>
{
    public async ValueTask<bool> Handle(
        AddIssueRelationCommand command,
        CancellationToken cancellationToken)
    {
        if (command.RelationType == IssueRelationType.BlockedBy)
        {
            throw new InvalidOperationException(
                "Use the blocker command for blocked_by relations.");
        }

        var issue = await repository.GetByIdAsync(
            command.IssueId,
            cancellationToken);
        var related = await repository.GetByIdAsync(
            command.RelatedIssueId,
            cancellationToken);

        if (issue is null || related is null)
            return false;

        if (issue.Id == related.Id)
            throw new InvalidOperationException(
                "An issue cannot relate to itself.");

        if (issue.ProjectId != related.ProjectId)
            throw new InvalidOperationException(
                "Related issues must belong to the same project.");

        var added = await repository.AddRelationAsync(
            issue.Id,
            related.Id,
            command.RelationType,
            cancellationToken);

        if (!added)
            return true;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
