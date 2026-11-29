using Microsoft.Extensions.DependencyInjection;

using Tark.Application.Interfaces.Services;
using Tark.Application.Mappings;
using Tark.Application.Services;

namespace Tark.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDependencies(
        this IServiceCollection services)
    {
        services.AddSingleton<ProjectMapper>();
        services.AddScoped<IProjectService, ProjectService>();
        return services;
    }
}
