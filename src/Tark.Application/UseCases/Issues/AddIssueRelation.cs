using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record AddIssueRelationCommand(
    Guid IssueId,
    Guid RelatedIssueId,
    IssueRelationType RelationType) : IRequest<bool>;

public sealed class AddIssueRelationHandler(
    IIssueRepository repository,
    IRepository<IssueRelation> relationRepository,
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

        var existing = await relationRepository.FirstOrDefaultAsync(
            relation => relation.IssueId == issue.Id &&
                relation.RelatedIssueId == related.Id &&
                relation.RelationType == command.RelationType,
            cancellationToken);

        if (existing is not null)
            return true;

        await relationRepository.AddAsync(
            new IssueRelation(
                issue.Id,
                related.Id,
                command.RelationType),
            cancellationToken);

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
