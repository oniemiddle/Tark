using System.Diagnostics;

using Avalonia.Interactivity;

using Tark.Localization;

using static Tark.Localization.LocalizedText;

using TKCode.Arc;

namespace Tark.Views;

/// <summary>
/// Minimal error surface for failures that stop the application. Uses code-behind
/// rather than bindings so it cannot be broken by the failure being reported.
/// </summary>
public partial class FatalErrorWindow : ArcWindow
{
    private string? _logDirectory;

    public FatalErrorWindow()
    {
        InitializeComponent();
    }

    public void Configure(
        string summary,
        Exception exception,
        string? logDirectory)
    {
        _logDirectory = logDirectory;

        var title = Localize(
            LanguageManager.Instance.ErrorView_Title,
            "Tark 启动失败");

        Title = title;
        TitleText.Text = title;

        MessageText.Text = summary +
            Environment.NewLine + Environment.NewLine +
            exception.GetBaseException().Message;

        LogPathText.IsVisible = !string.IsNullOrWhiteSpace(logDirectory);
        LogPathText.Text = logDirectory is null
            ? string.Empty
            : Localize(
                  LanguageManager.Instance.ErrorView_LogPath,
                  "日志目录：") +
              Environment.NewLine +
              logDirectory;

        OpenLogsButton.IsVisible = LogPathText.IsVisible;
        OpenLogsButton.Content = Localize(
            LanguageManager.Instance.ErrorView_OpenLogs,
            "打开日志目录");

        CloseButton.Content = Localize(
            LanguageManager.Instance.ErrorView_Close,
            "关闭");
    }

    private void OnOpenLogsClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_logDirectory))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = _logDirectory,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[FatalErrorWindow] Cannot open logs: {ex}");
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
