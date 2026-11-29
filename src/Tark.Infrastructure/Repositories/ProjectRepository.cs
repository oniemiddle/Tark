using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public class ProjectRepository(AppDbContext context) : IProjectRepository
{
    public async Task AddAsync(Project project)
    {
        await context.Projects.AddAsync(project);
    }

    public Task DeleteAsync(Project project)
    {
        context.Projects.Remove(project);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        return await context.Projects.ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(Guid id)
    {
        return await context.Projects.FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task UpdateAsync(Project project)
    {
        context.Projects.Update(project);
        return Task.CompletedTask;
    }
}
