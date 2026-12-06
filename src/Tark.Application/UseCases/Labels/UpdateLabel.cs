using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Labels;

public sealed record UpdateLabelCommand(
    Guid LabelId,
    LabelUpdateDto Label) : IRequest<bool>;

public sealed class UpdateLabelHandler(
    ILabelRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLabelCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateLabelCommand command,
        CancellationToken cancellationToken)
    {
        var label = await repository.GetByIdAsync(
            command.LabelId,
            cancellationToken);
        if (label is null)
            return false;

        var dto = command.Label;
        label.Rename(dto.Name);
        label.UpdateDescription(dto.Description);
        label.SetColor(dto.Color);
        label.SetSortOrder(dto.SortOrder);

        await repository.UpdateAsync(label, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
