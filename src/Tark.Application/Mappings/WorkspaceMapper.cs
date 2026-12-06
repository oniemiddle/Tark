using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workspaces;

namespace Tark.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class WorkspaceMapper
{
    public partial WorkspaceDto ToDto(Workspace source);

    public Workspace ToEntity(WorkspaceCreateDto source)
    {
        return new Workspace(
            source.Name,
            source.Slug,
            source.Logo,
            source.Timezone);
    }
}
