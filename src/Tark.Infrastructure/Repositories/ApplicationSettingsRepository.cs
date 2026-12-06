using Microsoft.EntityFrameworkCore;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain;
using Tark.Infrastructure.Data;

namespace Tark.Infrastructure.Repositories;

public sealed class ApplicationSettingsRepository(
    AppDbContext context)
    : IApplicationSettingsRepository
{
    public async Task<ApplicationSettings> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var settings = await context.ApplicationSettings
            .FirstOrDefaultAsync(
                settings => settings.Id == 1,
                cancellationToken);

        if (settings is not null)
            return settings;

        settings = ApplicationSettings.CreateDefault();

        await context.ApplicationSettings.AddAsync(
            settings,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return settings;
    }

    public async Task SaveAsync(
        ApplicationSettings settings,
        CancellationToken cancellationToken = default)
    {
        context.ApplicationSettings.Update(settings);

        await context.SaveChangesAsync(cancellationToken);
    }
}
