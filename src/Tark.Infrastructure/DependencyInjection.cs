using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Interfaces;
using Tark.Application.Interfaces.Repositories;
using Tark.Infrastructure.Data;
using Tark.Infrastructure.Repositories.Common;
using Tark.Infrastructure.Repositories.Planning;
using Tark.Infrastructure.Repositories.Projects;
using Tark.Infrastructure.Repositories.Risks;
using Tark.Infrastructure.Repositories.WorkItems;
using Tark.Infrastructure.Repositories.Workflow;
using Tark.Infrastructure.Repositories.Workspaces;

namespace Tark.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDependencies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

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
        services.AddScoped<IRiskRepository, RiskRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
