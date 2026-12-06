using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class IssueTypeMapper
{
    public partial IssueTypeDto ToDto(IssueType source);

    public IssueType ToEntity(IssueTypeCreateDto source)
    {
        var type = new IssueType(
            source.ProjectId,
            source.Name,
            source.Description);
        type.UpdateLogoProps(source.LogoPropsJson);
        return type;
    }
}
