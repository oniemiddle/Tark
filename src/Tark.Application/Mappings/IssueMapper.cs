using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class IssueMapper
{
    public partial IssueDto ToDto(Issue source);

    public Issue ToEntity(IssueCreateDto source, int sequenceId)
    {
        var issue = new Issue(
            source.ProjectId,
            sequenceId,
            source.Name,
            source.ParentId,
            source.StateId,
            source.TypeId,
            source.DescriptionJson);

        issue.UpdateDescription(
            source.DescriptionJson,
            source.DescriptionHtml,
            source.DescriptionStripped);
        issue.SetPriority(source.Priority);
        issue.SetDraft(source.IsDraft);
        issue.SetDates(source.StartDate, source.TargetDate);
        issue.SetEstimatePoint(source.EstimatePointId);

        return issue;
    }
}
