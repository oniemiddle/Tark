using Avalonia;

using Tark.Diagnostics;

using TKCode.Arc.Fonts;

namespace Tark.Desktop;

sealed class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        AppLog.Initialize();

        var exitCode = 0;

        try
        {
            exitCode = BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            FatalErrorReporter.Show(
                ex,
                "The application failed to start.");
            exitCode = 1;
        }
        finally
        {
            AppLog.Shutdown();
        }

        return exitCode;
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .WithArcFonts()
            .UseArcApp()
            .UseR3()
            .UseTarkAvaloniaLogging();
}
