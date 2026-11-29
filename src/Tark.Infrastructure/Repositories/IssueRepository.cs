using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public class IssueRepository(AppDbContext context) : IIssueRepository
{
    public async Task AddAsync(Issue issue)
    {
        await context.Issues.AddAsync(issue);
    }

    public Task DeleteAsync(Issue issue)
    {
        context.Issues.Remove(issue);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Issue>> GetAllAsync()
    {
        return await context.Issues.ToListAsync();
    }

    public async Task<Issue?> GetByIdAsync(Guid id)
    {
        return await context.Issues
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task UpdateAsync(Issue issue)
    {
        context.Issues.Update(issue);
        return Task.CompletedTask;
    }
}
