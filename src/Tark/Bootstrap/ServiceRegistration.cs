using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tark.Application;
using Tark.Infrastructure;

namespace Tark.Bootstrap;

public static class ServiceRegistration
{
    public static void RegisterServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddMediator();
        builder.Services.AddApplicationDependencies();
        builder.Services.AddInfrastructureDependencies(builder.Configuration);
        builder.Services.AddTarkDependencies();
        builder.Services.AddTransient<ApplicationStartup>();
    }
}
