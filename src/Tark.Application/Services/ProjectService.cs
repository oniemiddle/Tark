using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Application.Interfaces.Services;
using Tark.Application.Mappings;

namespace Tark.Application.Services;

public class ProjectService(IProjectRepository repository, IUnitOfWork unitOfWork, ProjectMapper mapper)
    : IProjectService
{
    public async Task<ProjectDto> AddAsync(ProjectCreateDto dto)
    {
        var project = mapper.ToEntity(dto);

        await repository.AddAsync(project);

        var result = await unitOfWork.SaveChangesAsync();
        if (result <= 0)
            throw new Exception("Product Creation Failed, Please Try again!");

        return mapper.ToDto(project);
    }

    public async Task<bool> CompleteAsync(Guid id)
    {
        var project = await repository.GetByIdAsync(id);
        if (project is null)
            return false;

        project.Complete();

        var result = await unitOfWork.SaveChangesAsync();

        return result > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var project = await repository.GetByIdAsync(id);
        if (project is null)
            return false;

        await repository.DeleteAsync(project);

        var result = await unitOfWork.SaveChangesAsync();

        return result > 0;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync()
    {
        var projects = await repository.GetAllAsync();
        return projects.Select(mapper.ToDto);
    }

    public async Task<ProjectDto?> GetByIdAsync(Guid id)
    {
        var project = await repository.GetByIdAsync(id);
        if (project is null)
            return null;

        return mapper.ToDto(project);
    }

    public async Task<bool> ReopenAsync(Guid id)
    {
        var project = await repository.GetByIdAsync(id);
        if (project is null)
            return false;

        project.Reopen();

        var result = await unitOfWork.SaveChangesAsync();

        return result > 0;
    }

    public async Task<bool> UpdateAsync(Guid id, ProjectUpdateDto dto)
    {
        var project = await repository.GetByIdAsync(id);
        if (project is null)
            return false;

        project.Rename(dto.Name);
        project.UpdateDescription(dto.Description);
        project.SetDeadline(dto.Deadline);
        project.SetPlannedEffort(dto.PlannedEffort);

        await repository.UpdateAsync(project);

        var result = await unitOfWork.SaveChangesAsync();

        return result > 0;
    }
}
