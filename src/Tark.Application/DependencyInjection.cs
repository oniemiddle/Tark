using Tark.Application.Services.Issues;
using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Mappings;
using Tark.Application.UseCases.Issues;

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

        services.AddSingleton<IssueSequenceLock>();
        services.AddScoped<IssueSequenceAllocator>();
        services.AddScoped<IssueWorkflowService>();
        services.AddScoped<IssueReferenceValidator>();
        services.AddScoped<IssueCascadeDeleter>();

        return services;
    }
}
