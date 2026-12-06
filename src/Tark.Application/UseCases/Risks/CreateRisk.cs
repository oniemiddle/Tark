using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Mappings;

namespace Tark.Application.UseCases.Risks;

public sealed record CreateRiskCommand(RiskCreateDto Risk)
    : IRequest<RiskDto>;

public sealed class CreateRiskHandler(
    IRiskRepository repository,
    IProjectRepository projectRepository,
    IIssueRepository issueRepository,
    IModuleRepository moduleRepository,
    ICycleRepository cycleRepository,
    IUnitOfWork unitOfWork,
    RiskMapper mapper)
    : IRequestHandler<CreateRiskCommand, RiskDto>
{
    public async ValueTask<RiskDto> Handle(
        CreateRiskCommand command,
        CancellationToken cancellationToken)
    {
        var dto = command.Risk;

        if (await projectRepository.GetByIdAsync(
                dto.ProjectId,
                cancellationToken) is null)
        {
            throw new InvalidOperationException(
                "Project was not found.");
        }

        await RiskLinkValidator.ValidateAsync(
            dto.ProjectId,
            dto.IssueId,
            dto.ModuleId,
            dto.CycleId,
            issueRepository,
            moduleRepository,
            cycleRepository,
            cancellationToken);

        var risk = mapper.ToEntity(dto);
        await repository.AddAsync(risk, cancellationToken);

        var result = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (result <= 0)
            throw new InvalidOperationException(
                "Risk creation failed.");

        return mapper.ToDto(risk);
    }
}
