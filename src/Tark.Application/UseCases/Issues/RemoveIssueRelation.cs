using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueRelationCommand(
    Guid IssueId,
    Guid RelatedIssueId,
    IssueRelationType RelationType) : IRequest<bool>;

public sealed class RemoveIssueRelationHandler(
    IIssueRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueRelationCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueRelationCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await repository.RemoveRelationAsync(
            command.IssueId,
            command.RelatedIssueId,
            command.RelationType,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
