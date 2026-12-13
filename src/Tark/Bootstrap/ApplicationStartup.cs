using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Tark.Infrastructure.Data;
using Tark.ViewModels;

namespace Tark.Bootstrap;

internal sealed partial class ApplicationStartup(
    IServiceScopeFactory scopes,
    DatabaseInitializer database,
    SetupCoordinator setup,
    MainViewModel main,
    ILogger<ApplicationStartup> logger)
{
    public async Task<MainViewModel?> RunAsync(CancellationToken token)
    {
        InitializingDatabase();
        await using (var scope = scopes.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await database.InitializeAsync(context, token);
        }

        var state = await setup.RunAsync(token);
        if (state is null)
            return null;

        await main.InitializeAsync(state, token);
        return main;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Initializing database.")]
    private partial void InitializingDatabase();
}
