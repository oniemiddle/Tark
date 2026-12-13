using Microsoft.EntityFrameworkCore;
using Tark.Application.Interfaces;

namespace Tark.Infrastructure.Data;

public sealed class DatabaseInitializer(IApplicationPaths paths, bool useDefaultLocation)
{
    public Task InitializeAsync(AppDbContext context, CancellationToken token)
    {
        if (useDefaultLocation)
            Directory.CreateDirectory(paths.DataDirectory);

        return context.Database.MigrateAsync(token);
    }
}
