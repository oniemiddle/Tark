using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Mappings;
using Tark.Application.UseCases.Issues;
using Tark.Application.UseCases.Projects;

namespace Tark.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDependencies(
        this IServiceCollection services)
    {
        services.AddSingleton<WorkspaceMapper>();
        services.AddSingleton<ProjectMapper>();
        services.AddSingleton<StateMapper>();
        services.AddSingleton<IssueTypeMapper>();
        services.AddSingleton<EstimateMapper>();
        services.AddSingleton<EstimatePointMapper>();
        services.AddSingleton<LabelMapper>();
        services.AddSingleton<IssueMapper>();
        services.AddSingleton<IssueLinkMapper>();
        services.AddSingleton<CycleMapper>();
        services.AddSingleton<ModuleMapper>();
        services.AddSingleton<ModuleLinkMapper>();
        services.AddSingleton<RiskMapper>();

        services.AddSingleton<IssueSequenceLock>();
        services.AddScoped<IssueCascadeDeleter>();
        services.AddScoped<ProjectCascadeDeleter>();

        return services;
    }
}
