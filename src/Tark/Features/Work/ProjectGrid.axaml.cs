using Avalonia.Controls;

namespace Tark.Views;

public partial class ProjectGrid : UserControl
{
    public ProjectGrid() => InitializeComponent();

    public static Avalonia.Data.Converters.FuncValueConverter<double, int> ColumnCount { get; } =
        new(width => Math.Max(1, (int)(width / 262)));
}
