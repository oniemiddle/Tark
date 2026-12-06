using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.IssueTypes;

public sealed record CreateIssueTypeCommand(IssueTypeCreateDto IssueType)
    : IRequest<IssueTypeDto>;

public sealed class CreateIssueTypeHandler(
    IIssueTypeRepository repository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    IssueTypeMapper mapper)
    : IRequestHandler<CreateIssueTypeCommand, IssueTypeDto>
{
    public async ValueTask<IssueTypeDto> Handle(
        CreateIssueTypeCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.IssueType;

        if (await projectRepository.GetByIdAsync(
                dto.ProjectId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Project was not found.");
        }

        var type = mapper.ToEntity(dto);
        await repository.AddAsync(type, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Issue type creation failed.");

        return mapper.ToDto(type);
    }
}
