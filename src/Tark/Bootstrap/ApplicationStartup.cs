using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tark.Infrastructure.Data;
using Tark.ViewModels;

namespace Tark.Bootstrap;

public sealed class ApplicationStartup(IServiceScopeFactory scopes,
    DatabaseInitializer database, SetupCoordinator setup, MainViewModel main,
    ILogger<ApplicationStartup> logger)
{
    public async Task<MainViewModel?> RunAsync(Func<string, string, Task<bool>> confirmImport,
        CancellationToken token = default)
    {
        logger.LogInformation("Initializing database.");
        await using (var scope = scopes.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (!await database.InitializeAsync(context, confirmImport, token))
                return null;
        }
        if (!await setup.RunAsync(token))
            return null;
        await main.InitializeAsync(token);
        return main;
    }
}
