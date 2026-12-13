using Avalonia.Controls;

namespace Tark.Views;

public partial class WorkItems : UserControl
{
    public WorkItems() => InitializeComponent();

    public static Avalonia.Data.Converters.FuncValueConverter<double, double> ColumnWidth { get; } =
        new(width =>
        {
            const double gap = 14;
            var columns = Math.Max(1, Math.Floor((width + gap) / (220 + gap)));
            return Math.Clamp(Math.Floor((width + gap) / columns) - gap, 220, 320);
        });
}
