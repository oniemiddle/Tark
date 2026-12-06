using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueRelationCommand(
    Guid IssueId,
    Guid RelatedIssueId,
    IssueRelationType RelationType) : IRequest<bool>;

public sealed class RemoveIssueRelationHandler(
    IRepository<IssueRelation> relationRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueRelationCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueRelationCommand command,
        CancellationToken cancellationToken)
    {
        var relation = await relationRepository.FirstOrDefaultAsync(
            item => item.IssueId == command.IssueId &&
                item.RelatedIssueId == command.RelatedIssueId &&
                item.RelationType == command.RelationType,
            cancellationToken);

        if (relation is null)
            return false;

        await relationRepository.DeleteAsync(
            relation,
            cancellationToken);

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
