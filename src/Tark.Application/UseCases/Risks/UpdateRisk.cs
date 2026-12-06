using Mediator;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;

namespace Tark.Application.UseCases.Risks;

public sealed record UpdateRiskCommand(
    Guid RiskId,
    RiskUpdateDto Risk) : IRequest<bool>;

public sealed class UpdateRiskHandler(
    IRiskRepository repository,
    IIssueRepository issueRepository,
    IModuleRepository moduleRepository,
    ICycleRepository cycleRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRiskCommand, bool>
{
    public async ValueTask<bool> Handle(
        UpdateRiskCommand command,
        CancellationToken cancellationToken)
    {
        var risk = await repository.GetByIdAsync(
            command.RiskId,
            cancellationToken);
        if (risk is null)
            return false;

        var dto = command.Risk;

        await RiskLinkValidator.ValidateAsync(
            risk.ProjectId,
            dto.IssueId,
            dto.ModuleId,
            dto.CycleId,
            issueRepository,
            moduleRepository,
            cycleRepository,
            cancellationToken);

        risk.Rename(dto.Name);
        risk.UpdateDescription(dto.Description);
        risk.SetAssessment(
            dto.Probability,
            dto.Impact,
            dto.Severity);
        risk.SetStatus(dto.Status);
        risk.SetMitigation(dto.Mitigation);
        risk.SetDueDate(dto.DueDate);
        risk.LinkIssue(dto.IssueId);
        risk.LinkModule(dto.ModuleId);
        risk.LinkCycle(dto.CycleId);

        await repository.UpdateAsync(risk, cancellationToken);
        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0;
    }
}
