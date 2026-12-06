using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories;
using Tark.Infrastructure.Repositories.Planning;
using Tark.Infrastructure.Repositories.Projects;
using Tark.Infrastructure.Repositories.Workflow;
using Tark.Infrastructure.Repositories.WorkItems;
using Tark.Infrastructure.Repositories.Workspaces;

namespace Tark.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDependencies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);

        // TODO: db.sqlite 目前按进程工作目录解析，位置不稳定；
        // 应改为固定路径（如 %LOCALAPPDATA%\Tark\db.sqlite），并接入 ApplicationSettings.DataDirectory。
        var connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlite(connectionString);
        });

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped<IApplicationSettingsRepository, ApplicationSettingsRepository>();
        services.AddScoped<IWorkspaceRepository, WorkspaceRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IStateRepository, StateRepository>();
        services.AddScoped<IIssueTypeRepository, IssueTypeRepository>();
        services.AddScoped<IEstimateRepository, EstimateRepository>();
        services.AddScoped<IEstimatePointRepository, EstimatePointRepository>();
        services.AddScoped<ILabelRepository, LabelRepository>();
        services.AddScoped<IIssueRepository, IssueRepository>();
        services.AddScoped<ICycleRepository, CycleRepository>();
        services.AddScoped<IModuleRepository, ModuleRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
