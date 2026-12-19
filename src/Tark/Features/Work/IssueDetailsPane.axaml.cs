using Avalonia.Controls;
using Avalonia.Interactivity;

using Tark.ViewModels;

namespace Tark.Views;

public partial class IssueDetailsPane : UserControl
{
    public IssueDetailsPane() => InitializeComponent();

    private async void OpenLink(object? sender, RoutedEventArgs args)
    {
        if (sender is not Control { DataContext: LinkRow link } || DataContext is not IssueDetails details)
            return;
        try
        {
            details.OpenFailed = !LinkRow.IsWebUrl(link.Url) || TopLevel.GetTopLevel(this) is not { } top
                || !await top.Launcher.LaunchUriAsync(new Uri(link.Url));
        }
        catch (Exception)
        {
            details.OpenFailed = true;
        }
    }
}
