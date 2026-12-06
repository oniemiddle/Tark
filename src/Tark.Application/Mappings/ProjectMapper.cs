using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Projects;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ProjectMapper
{
    public partial ProjectDto ToDto(Project source);

    public Project ToEntity(ProjectCreateDto source)
    {
        var project = new Project(
            source.WorkspaceId,
            source.Name,
            source.Identifier,
            source.Description);
        project.UpdateAppearance(source.Emoji, source.CoverImage);
        project.SetTimezone(source.Timezone);
        return project;
    }
}
