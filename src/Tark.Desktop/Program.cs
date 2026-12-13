using System.Runtime.InteropServices;

using Avalonia;

using Tark.Diagnostics;

using TKCode.Arc.Fonts;

namespace Tark.Desktop;

static partial class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (OperatingSystem.IsWindows())
            FatalErrorReporter.NativeFallback = static message => MessageBoxW(0, message, "Tark", 0x10) != 0;
        AppLog.Initialize();

        try
        {
            return BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            FatalErrorReporter.Show(
                ex,
                "The application failed to start.", useWindow: false);
            return 1;
        }
        finally
        {
            FatalErrorReporter.NativeFallback = null;
            AppLog.Shutdown();
        }
    }

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int MessageBoxW(nint owner, string message, string title, uint type);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .WithArcFonts()
            .UseArcApp()
            .UseR3()
            .UseTarkAvaloniaLogging();
}
