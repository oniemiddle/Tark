using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.IssueTypes;

public sealed record UpdateIssueTypeCommand(
    Guid IssueTypeId,
    IssueTypeUpdateDto IssueType) : IRequest<bool>;

public sealed class UpdateIssueTypeHandler(
    IIssueTypeRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateIssueTypeCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateIssueTypeCommand command,
        CancellationToken cancellationToken)
    {
        var type = await repository.GetByIdAsync(
            command.IssueTypeId,
            cancellationToken);
        if (type is null)
            return false;

        var dto = command.IssueType;
        type.Rename(dto.Name);
        type.UpdateDescription(dto.Description);
        type.UpdateLogoProps(dto.LogoPropsJson);
        type.SetActive(dto.IsActive);

        await repository.UpdateAsync(type, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
