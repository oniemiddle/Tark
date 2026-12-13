using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

using Tark.ViewModels;
using TKCode.Arc;

namespace Tark.Views;

public partial class IssueComposer : UserControl
{
    public IssueComposer() => InitializeComponent();

    private void OnOpened(object? sender, EventArgs args)
    {
        SetExpanded(false);
        Dispatcher.UIThread.Post(() => TitleBox.Focus(), DispatcherPriority.Input);
    }

    private void ToggleLayout(object? sender, RoutedEventArgs args) =>
        SetExpanded(!Root.Classes.Contains("expanded"));

    private void Bold(object? sender, RoutedEventArgs args) =>
        DescriptionBox.Editor?.ToggleMark(RichTextMark.Bold);

    private void BulletList(object? sender, RoutedEventArgs args) =>
        DescriptionBox.Editor?.SetBlockType(RichTextBlockType.BulletedList);

    private void EditLink(object? sender, RoutedEventArgs args) =>
        DescriptionBox.Editor?.EditLink();

    private void SetExpanded(bool expanded)
    {
        Root.Classes.Set("expanded", expanded);
        if (Composer.Surface is { } surface)
        {
            surface.MaxWidth = 1000;
            surface.Width = expanded ? 1000 : 800;
        }
    }

    private void ClearParent(object? sender, RoutedEventArgs args) =>
        ((WorkspaceBoard)DataContext!).ParentItem = null;

    private void ClearCycle(object? sender, RoutedEventArgs args) =>
        ((WorkspaceBoard)DataContext!).SelectedCycle = null;

    private void ClearModule(object? sender, RoutedEventArgs args) =>
        ((WorkspaceBoard)DataContext!).SelectedModule = null;
}
