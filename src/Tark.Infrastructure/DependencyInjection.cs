using Tark.Application.Interfaces.Queries;
using Tark.Application.UseCases.Projects;
using Tark.Infrastructure.Queries;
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

        var configured = configuration.GetConnectionString("DefaultConnection");
        services.AddSingleton<IApplicationPaths>(ApplicationPaths.Default);
        services.AddSingleton(sp => new DatabaseInitializer(
            sp.GetRequiredService<IApplicationPaths>(), string.IsNullOrWhiteSpace(configured)));
        services.AddDbContext<AppDbContext>((provider, options) =>
            options.UseSqlite(ApplicationPaths.Resolve(configured,
                provider.GetRequiredService<IApplicationPaths>())));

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
        services.AddScoped<IWorkspaceQueries, WorkspaceQueries>();
        services.AddScoped<IProjectQueries, ProjectQueries>();
        services.AddScoped<IIssueQueries, IssueQueries>();
        services.AddScoped<IProjectCascadeDeleter, ProjectCascadeDeleter>();

        return services;
    }
}
