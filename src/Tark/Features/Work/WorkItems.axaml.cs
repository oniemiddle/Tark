using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

using Tark.Application.UseCases.Issues;
using Tark.ViewModels;

using TKCode.Arc.Icons.Lucide;

using Arc = TKCode.Arc;

namespace Tark.Views;

public partial class WorkItems : UserControl
{
    public WorkItems()
    {
        InitializeComponent();
        // Handle modified Enter before the focused button opens the editor.
        AddHandler(KeyDownEvent, OnRowKeyDown, RoutingStrategies.Tunnel);
    }

    private void OnErrorClosed(object? sender, Arc.OverlayClosedEventArgs e) =>
        (DataContext as WorkspaceBoard)?.CloseActionsCommand.Execute(null);

    private void OnRowChanged(object? sender, EventArgs e)
    {
        if (sender is not Button button)
            return;
        if (button.DataContext is not WorkRow row || DataContext is not WorkspaceBoard board)
        {
            Arc.ContextMenu.SetMenu(button, null);
            return;
        }

        void Run(WorkAction action, WorkflowState? state = null)
        {
            if (button.DataContext != row || DataContext != board || board.ApplyActionCommand.IsRunning
                || board.EditorOpen || board.ConfirmingDelete)
                return;
            board.SelectActionRowCommand.Execute(row);
            if (state is not null)
                board.NextState = state;
            board.ApplyActionCommand.Execute(action);
        }

        var text = ViewModelBase.Strings;
        var menu = new Arc.MenuSurface();
        menu.Items.Add(WorkMenus.Entry(text.Work_EditItem, LucideIconKind.Pencil, () => board.EditItemCommand.Execute(row), "F2"));
        if (!row.Item.IsArchived)
        {
            menu.Items.Add(WorkMenus.Entry(row.CompletionLabel,
                row.Item.IsCompleted ? LucideIconKind.Undo2 : LucideIconKind.CircleCheck, () => Run(WorkAction.Toggle), "Ctrl+Enter"));
            var states = WorkMenus.Entry(text.Work_State, LucideIconKind.CircleDot);
            foreach (var state in board.States.Where(s => s.ProjectId == row.Project.Id))
            {
                var entry = new Arc.MenuEntry
                {
                    Header = state.Name,
                    Icon = Lucide.Geometry(state.Id == row.Item.StateId ? LucideIconKind.Check : LucideIconKind.Circle)
                };
                entry.Click += (_, _) => Run(WorkAction.Move, state);
                states.Items.Add(entry);
            }
            if (states.Items.Count > 0)
                menu.Items.Add(states);
        }
        menu.Items.Add(WorkMenus.Entry(row.ArchiveLabel,
            row.Item.IsArchived ? LucideIconKind.ArchiveRestore : LucideIconKind.Archive, () => Run(WorkAction.Archive), separator: true));
        var delete = WorkMenus.Entry(text.Work_Delete, LucideIconKind.Trash2, () => Run(WorkAction.Delete), "Delete");
        delete.IsDestructive = true;
        menu.Items.Add(delete);
        Arc.ContextMenu.SetMenu(button, menu);
    }

    private void OnRowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Source is not Button { DataContext: WorkRow row } button || DataContext is not WorkspaceBoard board
            || button.Command != board.EditItemCommand
            || board.ApplyActionCommand.IsRunning || board.EditorOpen)
            return;
        var toggle = e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control;
        if (toggle && row.Item.IsArchived)
            return;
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
                board.SelectActionRowCommand.Execute(row);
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
