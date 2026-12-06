using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workflow;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class LabelMapper
{
    public partial LabelDto ToDto(Label source);

    public Label ToEntity(LabelCreateDto source)
    {
        var label = new Label(
            source.WorkspaceId,
            source.Name,
            source.Color,
            source.ProjectId,
            source.ParentId,
            source.SortOrder);
        label.UpdateDescription(source.Description);
        return label;
    }
}
