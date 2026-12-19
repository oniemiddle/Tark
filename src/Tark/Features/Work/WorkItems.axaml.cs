using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

using Tark.ViewModels;

namespace Tark.Views;

public partial class WorkItems : UserControl
{
    public WorkItems()
    {
        InitializeComponent();
        // Handle modified Enter before the focused button opens the editor.
        AddHandler(KeyDownEvent, OnRowKeyDown, RoutingStrategies.Tunnel);
    }

    private void OnRowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Source is not Button { DataContext: WorkRow row } button || DataContext is not WorkspaceBoard board
            || button.Command != board.EditItemCommand
            || board.ApplyActionCommand.IsRunning || board.EditorOpen)
            return;
        var toggle = e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control;
        if (!toggle && (e.KeyModifiers != KeyModifiers.None || e.Key is not (Key.Delete or Key.Escape or Key.F2)))
            return;
        e.Handled = true;
        if (e.Key == Key.Escape)
            board.CloseActionsCommand.Execute(null);
        else if (e.Key == Key.F2)
            board.EditItemCommand.Execute(row);
        else
        {
            if (board.ActionRow != row)
                board.ToggleActionsCommand.Execute(row);
            // Repeated Delete key events must never confirm deletion.
            if (!board.ConfirmingDelete)
                board.ApplyActionCommand.Execute(toggle ? WorkAction.Toggle : WorkAction.Delete);
        }
    }

    public static Avalonia.Data.Converters.FuncValueConverter<double, double> ColumnWidth { get; } =
        new(width =>
        {
            const double gap = 14;
            var columns = Math.Max(1, Math.Floor((width + gap) / (220 + gap)));
            return Math.Clamp(Math.Floor((width + gap) / columns) - gap, 220, 320);
        });
}
