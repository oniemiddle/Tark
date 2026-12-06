using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.WorkItems;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class IssueLinkMapper
{
    public partial IssueLinkDto ToDto(IssueLink source);

    public IssueLink ToEntity(IssueLinkCreateDto source)
    {
        return new IssueLink(
            source.IssueId,
            source.Title,
            source.Url);
    }
}
