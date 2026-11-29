using Riok.Mapperly.Abstractions;
using Tark.Application.DTOs;
using Tark.Domain.Entities;

namespace Tark.Application.Mappings;

[Mapper]
public partial class IssueMapper
{
    public partial IssueDto ToDto(Issue source);

    [MapperIgnoreTarget(nameof(Issue.Id))]
    [MapperIgnoreTarget(nameof(Issue.CreatedAt))]
    public partial Issue ToEntity(IssueCreateDto source);
}
