using Mediator;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Labels;

public sealed record DeleteLabelCommand(Guid LabelId)
    : IRequest<bool>;

public sealed class DeleteLabelHandler(
    ILabelRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLabelCommand, bool>
{
    public async ValueTask<bool> Handle(
        DeleteLabelCommand command,
        CancellationToken cancellationToken)
    {
        var label = await repository.GetByIdAsync(
            command.LabelId,
            cancellationToken);
        if (label is null)
            return false;

        await repository.RemoveFromAllIssuesAsync(
            label.Id,
            cancellationToken);

        // Reparent children onto the deleted label's parent so they stay
        // reachable instead of pointing at a soft-deleted row.
        var children = await repository.ListAsync(
            child => child.ParentId == label.Id,
            cancellationToken);
        foreach (var child in children)
        {
            child.SetParent(label.ParentId);
            await repository.UpdateAsync(child, cancellationToken);
        }

        await repository.DeleteAsync(label, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
