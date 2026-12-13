using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Tark.Application;
using Tark.Diagnostics;
using Tark.Infrastructure;

namespace Tark.Bootstrap;

internal static class ApplicationBootstrapper
{
    public static IHost Build(string[]? args)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });
        builder.ConfigureContainer(new DefaultServiceProviderFactory(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        }));
        builder.AddTarkLogging();
        builder.Services.AddMediator();
        builder.Services.AddApplicationDependencies();
        builder.Services.AddInfrastructureDependencies(builder.Configuration);
        builder.Services.AddTarkDependencies();
        builder.Services.AddTransient<ApplicationStartup>();
        return builder.Build();
    }
}
