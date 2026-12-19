using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

using Tark.ViewModels;

namespace Tark.Views;

public partial class IssueDetailsPane : UserControl
{
    public IssueDetailsPane() => InitializeComponent();

    private void AttachFile(object? sender, RoutedEventArgs args) => PickFile(false);
    private void LinkPage(object? sender, RoutedEventArgs args) => PickFile(true);

    internal async void PickFile(bool page)
    {
        if (TopLevel.GetTopLevel(this) is not { } top || DataContext is not IssueDetails details)
            return;
        details.FileFailed = false;
        try
        {
            var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                AllowMultiple = false,
                FileTypeFilter = page
                    ? [new FilePickerFileType("Markdown") { Patterns = ["*.md", "*.markdown"] }]
                    : [FilePickerFileTypes.All]
            });
            if (files.Count == 0)
                return;
            using var file = files[0];
            if (DataContext != details)
                return;
            if (file.TryGetLocalPath() is { } path)
                details.AddFile(path);
            else
                details.FileFailed = true;
        }
        catch (Exception)
        {
            details.FileFailed = true;
        }
    }

    private async void OpenLink(object? sender, RoutedEventArgs args)
    {
        if (sender is not Control { DataContext: LinkRow link } || DataContext is not IssueDetails details)
            return;
        try
        {
            if (TopLevel.GetTopLevel(this) is not { } top)
                return;
            // A stored file may be executable. Reveal its directory without running the file.
            if (link.LocalPath is { } path)
                details.OpenFailed = !File.Exists(path) || new FileInfo(path).Directory is not { } directory
                    || !await top.Launcher.LaunchDirectoryInfoAsync(directory);
            else
                details.OpenFailed = !LinkRow.IsWebUrl(link.Url)
                    || !await top.Launcher.LaunchUriAsync(new Uri(link.Url));
        }
        catch (Exception)
        {
            details.OpenFailed = true;
        }
    }
}
