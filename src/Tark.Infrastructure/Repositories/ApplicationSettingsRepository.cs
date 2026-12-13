using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public sealed class ApplicationSettingsRepository(
    AppDbContext context)
    : IApplicationSettingsRepository
{
    public Task<ApplicationSettings?> FindAsync(CancellationToken cancellationToken) =>
        context.ApplicationSettings.SingleOrDefaultAsync(x => x.Id == 1, cancellationToken);

    public async Task AddAsync(ApplicationSettings settings, CancellationToken cancellationToken)
    {
        await context.ApplicationSettings.AddAsync(settings, cancellationToken);
    }
}
