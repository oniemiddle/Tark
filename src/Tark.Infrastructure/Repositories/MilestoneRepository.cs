using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public class MilestoneRepository(AppDbContext context) : IMilestoneRepository
{
    public async Task AddAsync(Milestone milestone)
    {
        await context.Milestones.AddAsync(milestone);
    }

    public Task DeleteAsync(Milestone milestone)
    {
        context.Milestones.Remove(milestone);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Milestone>> GetAllAsync()
    {
        return await context.Milestones
            .Where(x => !x.IsSystemGenerated)
            .ToListAsync();
    }

    public async Task<Milestone?> GetByIdAsync(Guid id)
    {
        return await context.Milestones
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsSystemGenerated);
    }

    public async Task<Milestone?> GetForPhaseAsync(Guid id)
    {
        return await context.Milestones
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Milestone?> GetSystemDefaultForProjectAsync(Guid projectId)
    {
        return await context.Milestones
            .FirstOrDefaultAsync(x =>
                x.ProjectId == projectId && x.IsSystemGenerated);
    }

    public Task UpdateAsync(Milestone milestone)
    {
        context.Milestones.Update(milestone);
        return Task.CompletedTask;
    }
}
