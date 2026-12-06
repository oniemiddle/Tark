using Avalonia.Controls;
using Avalonia.Interactivity;

using TKCode.Arc;

using Tark.Navigation;
using Tark.ViewModels;

namespace Tark.Views;

public partial class MainView : UserControl, IViewFor<MainViewModel>
{
    public MainView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.PageHost.SetSidebarKeys(EnumerateSidebarKeys(Nav));
        }
    }

    private static IEnumerable<string> EnumerateSidebarKeys(Sidebar sidebar)
    {
        foreach (var section in sidebar.Sections)
        {
            foreach (var item in section.Items)
            {
                foreach (var key in EnumerateSidebarKeys(item))
                {
                    yield return key;
                }
            }
        }
    }

    private static IEnumerable<string> EnumerateSidebarKeys(SidebarItem item)
    {
        // Parents open and close rather than being selected, and action rows are never
        // selected; only leaf pages can carry the sidebar selection.
        if (!item.HasChildren &&
            !item.IsAction &&
            !string.IsNullOrEmpty(item.Key))
        {
            yield return item.Key;
        }

        if (!item.HasChildren)
        {
            yield break;
        }

        foreach (var child in item.Items)
        {
            foreach (var key in EnumerateSidebarKeys(child))
            {
                yield return key;
            }
        }
    }
}
