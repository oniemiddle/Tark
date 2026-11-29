using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public class PhaseRepository(AppDbContext context) : IPhaseRepository
{
    public async Task AddAsync(Phase phase)
    {
        await context.Phases.AddAsync(phase);
    }

    public Task DeleteAsync(Phase phase)
    {
        context.Phases.Remove(phase);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Phase>> GetAllAsync()
    {
        return await context.Phases
            .Where(x => !x.IsSystemGenerated)
            .ToListAsync();
    }

    public async Task<Phase?> GetByIdAsync(Guid id)
    {
        return await context.Phases
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsSystemGenerated);
    }

    public async Task<Phase?> GetForTaskItemAsync(Guid id)
    {
        return await context.Phases
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Phase?> GetSystemDefaultForMilestoneAsync(Guid milestoneId)
    {
        return await context.Phases
            .FirstOrDefaultAsync(x =>
                x.MilestoneId == milestoneId && x.IsSystemGenerated);
    }

    public Task UpdateAsync(Phase phase)
    {
        context.Phases.Update(phase);
        return Task.CompletedTask;
    }
}
