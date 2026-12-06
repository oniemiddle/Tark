using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Tark.Application;
using Tark.Infrastructure;
using Tark.Infrastructure.Data;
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
            // 以程序所在目录为内容根，避免从不同工作目录启动时找不到 appsettings.json
            var builder = Host.CreateApplicationBuilder(
                new HostApplicationBuilderSettings
                {
                    Args = desktop.Args,
                    ContentRootPath = AppContext.BaseDirectory
                });

            ConfigureHostBuilder(builder);

            _host = builder.Build();

            // 初始化期间禁止自动退出
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            desktop.Exit += (_, _) => _host?.Dispose();

            _ = StartApplicationAsync(desktop);
        }
        else if (Design.IsDesignMode)
        {
            var builder = Host.CreateApplicationBuilder(
                new HostApplicationBuilderSettings
                {
                    ContentRootPath = AppContext.BaseDirectory
                });
            ConfigureHostBuilder(builder);

            _host = builder.Build();
        }
        else
        {
            throw new PlatformNotSupportedException(
                "Expect to run on Desktop OS");
        }

        base.OnFrameworkInitializationCompleted();
    }

    private async Task StartApplicationAsync(
        IClassicDesktopStyleApplicationLifetime desktop)
    {
        try
        {
            // 首次运行时创建数据库并应用迁移
            await using (var scope = _host!.Services.CreateAsyncScope())
            {
                var dbContext = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                await dbContext.Database.MigrateAsync();
            }

            // TODO: SetupCoordinator 依赖 scoped 的 IMediator / Repository，却从根容器解析；
            // 后续应按窗口或流程创建 scope。
            var coordinator = _host.Services
                .GetRequiredService<SetupCoordinator>();

            // 执行初始化流程
            var completed = await coordinator.RunAsync();

            if (!completed)
            {
                // 用户取消初始化
                desktop.Shutdown();
                return;
            }

            // 初始化完成，启动主窗口
            var mainWindow = _host.Services
                .GetRequiredService<MainWindow>();

            mainWindow.DataContext = _host.Services
                .GetRequiredService<MainViewModel>();

            desktop.MainWindow = mainWindow;

            mainWindow.Show();

            // 恢复正常窗口生命周期
            desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;
        }
        catch (Exception ex)
        {
            // TODO: 使用 ILogger<App> 记录异常
            System.Diagnostics.Debug.WriteLine(ex);

            desktop.Shutdown();
        }
    }

    private static void ConfigureHostBuilder(
        IHostApplicationBuilder builder)
    {
        builder.Services.AddMediator();
        builder.Services.AddApplicationDependencies();
        builder.Services.AddInfrastructureDependencies(
            builder.Configuration);
        builder.Services.AddTarkDendencies();
    }
}
