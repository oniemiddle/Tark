using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tark.Diagnostics;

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
        builder.RegisterServices();
        return builder.Build();
    }
}
