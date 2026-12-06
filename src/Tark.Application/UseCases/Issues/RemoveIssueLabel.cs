using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.UseCases.Issues;

public sealed record RemoveIssueLabelCommand(
    Guid IssueId,
    Guid LabelId) : IRequest<bool>;

public sealed class RemoveIssueLabelHandler(
    IRepository<IssueLabel> issueLabelRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveIssueLabelCommand, bool>
{
    public async ValueTask<bool> Handle(
        RemoveIssueLabelCommand command,
        CancellationToken cancellationToken)
    {
        var link = await issueLabelRepository.FirstOrDefaultAsync(
            item => item.IssueId == command.IssueId &&
                item.LabelId == command.LabelId,
            cancellationToken);

        if (link is null)
            return false;

        await issueLabelRepository.DeleteAsync(link, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
