using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueLabelCommand(
    Guid IssueId,
    Guid LabelId) : IRequest<bool>;

public sealed class RemoveIssueLabelHandler(
    IIssueRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueLabelCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueLabelCommand command,
        CancellationToken cancellationToken)
    {
        var removed = await repository.RemoveLabelAsync(
            command.IssueId,
            command.LabelId,
            cancellationToken);

        if (!removed)
            return false;

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
