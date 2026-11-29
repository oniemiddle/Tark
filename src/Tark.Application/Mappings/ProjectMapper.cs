using Riok.Mapperly.Abstractions;

using Tark.Application.DTOs;
using Tark.Domain.Entities;

namespace Tark.Application.Mappings;

[Mapper]
public partial class ProjectMapper
{
    public partial ProjectDto ToDto(Project source);

    [MapperIgnoreTarget(nameof(Project.Id))]
    [MapperIgnoreTarget(nameof(Project.IsCompleted))]
    [MapperIgnoreTarget(nameof(Project.CreatedAt))]
    [MapperIgnoreTarget(nameof(Project.CompletedAt))]
    public partial Project ToEntity(ProjectUpdateDto source);

    [MapperIgnoreTarget(nameof(Project.Id))]
    [MapperIgnoreTarget(nameof(Project.IsCompleted))]
    [MapperIgnoreTarget(nameof(Project.CreatedAt))]
    [MapperIgnoreTarget(nameof(Project.CompletedAt))]
    public partial Project ToEntity(ProjectCreateDto source);
}
