using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Mappings;

namespace Tark.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDependencies(
        this IServiceCollection services)
    {
        services.AddSingleton<ProjectMapper>();
        services.AddSingleton<MilestoneMapper>();
        services.AddSingleton<PhaseMapper>();
        services.AddSingleton<TaskItemMapper>();
        services.AddSingleton<RiskMapper>();
        services.AddSingleton<IssueMapper>();
        return services;
    }
}
