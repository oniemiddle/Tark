using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public class RiskRepository(AppDbContext context) : IRiskRepository
{
    public async Task AddAsync(Risk risk)
    {
        await context.Risks.AddAsync(risk);
    }

    public Task DeleteAsync(Risk risk)
    {
        context.Risks.Remove(risk);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Risk>> GetAllAsync()
    {
        return await context.Risks.ToListAsync();
    }

    public async Task<Risk?> GetByIdAsync(Guid id)
    {
        return await context.Risks
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task UpdateAsync(Risk risk)
    {
        context.Risks.Update(risk);
        return Task.CompletedTask;
    }
}
