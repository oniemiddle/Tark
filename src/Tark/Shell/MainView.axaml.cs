using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Layout;

using Tark.Navigation;
using Tark.ViewModels;

using TKCode.Arc.Icons.Lucide;

namespace Tark.Views;

public partial class MainView : UserControl, IViewFor<MainViewModel>
{
    public static FuncValueConverter<SidebarItemViewModel, object?> SidebarIcon { get; } =
        new(item => item switch
        {
            { Emoji: { Length: > 0 } emoji } => new TextBlock
            {
                Text = emoji,
                FontSize = 15,
                Width = 16,
                TextAlignment = Avalonia.Media.TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            },
            { Icon: { } kind } => Lucide.Geometry(kind),
            _ => null
        });

    public MainView()
    {
        InitializeComponent();
    }

    private void ToggleSidebar(object? sender, Avalonia.Interactivity.RoutedEventArgs args) =>
        Nav.ToggleCollapsed();
}
