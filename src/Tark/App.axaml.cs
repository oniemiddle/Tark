using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using Tark.Bootstrap;
using Tark.Diagnostics;

namespace Tark;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AppLog.Initialize();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            _ = new DesktopLifetime(desktop).StartAsync();
        else if (!Design.IsDesignMode)
            throw new PlatformNotSupportedException("No adapter for this application lifetime.");

        base.OnFrameworkInitializationCompleted();
    }
}
