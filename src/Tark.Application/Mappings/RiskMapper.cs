using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Risks;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class RiskMapper
{
    public partial RiskDto ToDto(Risk source);

    public Risk ToEntity(RiskCreateDto source)
    {
        var risk = new Risk(
            source.ProjectId,
            source.Name,
            source.Description);
        risk.SetAssessment(
            source.Probability,
            source.Impact,
            source.Severity);
        risk.SetStatus(source.Status);
        risk.SetMitigation(source.Mitigation);
        risk.SetDueDate(source.DueDate);
        risk.LinkIssue(source.IssueId);
        risk.LinkModule(source.ModuleId);
        risk.LinkCycle(source.CycleId);
        return risk;
    }
}
