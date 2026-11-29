using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Tark.Application;
using Tark.Infrastructure;
using Tark.ViewModels;
using Tark.Views;

namespace Tark;

public partial class App : Avalonia.Application
{
    private IHost? _host;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var builder = Host.CreateApplicationBuilder(desktop.Args);

            builder.Services.AddMediator();
            builder.Services.AddApplicationDependencies();
            builder.Services.AddInfrastructureDependencies(builder.Configuration);
            builder.Services.AddTarkDendencies();

            _host = builder.Build();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(_host.Services)
            };
        }
        else
        {
            throw new PlatformNotSupportedException("Expect to run on Desktop OS");
        }

        base.OnFrameworkInitializationCompleted();
    }
}
