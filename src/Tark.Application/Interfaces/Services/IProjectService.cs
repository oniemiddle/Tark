
using Tark.Application.DTOs;

namespace Tark.Application.Interfaces.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllAsync();

    Task<ProjectDto?> GetByIdAsync(Guid id);

    Task<ProjectDto> AddAsync(ProjectCreateDto dto);

    Task<bool> UpdateAsync(Guid id, ProjectUpdateDto dto);

    Task<bool> DeleteAsync(Guid id);

    Task<bool> CompleteAsync(Guid id);

    Task<bool> ReopenAsync(Guid id);
}
