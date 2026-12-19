using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

using Tark.Domain.Enums;
using Tark.Navigation;
using Tark.ViewModels;

using TKCode.Arc;
using TKCode.Arc.Icons.Lucide;

namespace Tark.Views;

public partial class IssueEditor : UserControl, IViewFor<WorkspaceBoard>
{
    public static Avalonia.Data.Converters.FuncValueConverter<int, bool> HasCount { get; } = new(n => n > 0);

    public IssueEditor() => InitializeComponent();

    private void OnOpened(object? sender, EventArgs args)
    {
        if (DataContext is WorkspaceBoard board)
        {
            SetExpanded(board.EditingExistingIssue);
            SetContextMenu(board);
        }
        Dispatcher.UIThread.Post(() => TitleBox.Focus(), DispatcherPriority.Input);
    }

    private void SetContextMenu(WorkspaceBoard board)
    {
        var text = ViewModelBase.Strings;
        var menu = new MenuSurface();
        if (!board.IsDrafts)
        {
            var children = WorkMenus.Entry(text.Work_SubItems, LucideIconKind.Network);
            void Child(string mode)
            {
                if (board.Details is not { } details)
                    return;
                details.ChildMode = mode;
                board.OpenSectionCommand.Execute("children");
            }
            children.Items.Add(WorkMenus.Entry(text.Work_Existing, LucideIconKind.ListPlus, () => Child("existing")));
            children.Items.Add(WorkMenus.Entry(text.Work_NewChild, LucideIconKind.Plus, () => Child("new")));
            menu.Items.Add(children);
        }

        var dependencies = WorkMenus.Entry(text.Work_Dependencies, LucideIconKind.GitBranch);
        void Dependency(string direction)
        {
            if (board.Details is not { } details)
                return;
            details.Direction = direction;
            board.OpenSectionCommand.Execute("dependencies");
        }
        dependencies.Items.Add(WorkMenus.Entry(text.Work_BlockedBy, LucideIconKind.ArrowLeft, () => Dependency("blockedBy")));
        dependencies.Items.Add(WorkMenus.Entry(text.Work_Blocks, LucideIconKind.ArrowRight, () => Dependency("blocks")));
        menu.Items.Add(dependencies);

        var relations = WorkMenus.Entry(text.Work_Relations, LucideIconKind.Share2);
        void Relation(IssueRelationType type)
        {
            if (board.Details is not { } details)
                return;
            details.Relation = type;
            board.OpenSectionCommand.Execute("relations");
        }
        relations.Items.Add(WorkMenus.Entry(text.Work_RelatesTo, LucideIconKind.Link, () => Relation(IssueRelationType.RelatesTo)));
        relations.Items.Add(WorkMenus.Entry(text.Work_Duplicate, LucideIconKind.Copy, () => Relation(IssueRelationType.Duplicate)));
        relations.Items.Add(WorkMenus.Entry(text.Work_StartBefore, LucideIconKind.CalendarClock, () => Relation(IssueRelationType.StartBefore)));
        relations.Items.Add(WorkMenus.Entry(text.Work_FinishBefore, LucideIconKind.CalendarCheck, () => Relation(IssueRelationType.FinishBefore)));
        relations.Items.Add(WorkMenus.Entry(text.Work_ImplementedBy, LucideIconKind.CircleCheck, () => Relation(IssueRelationType.ImplementedBy)));
        menu.Items.Add(relations);
        menu.Items.Add(WorkMenus.Entry(text.Work_External, LucideIconKind.ExternalLink, () => board.OpenSectionCommand.Execute("links"), separator: true));
        menu.Items.Add(WorkMenus.Entry(text.Work_Attach, LucideIconKind.Paperclip, () => PickFile(false)));
        menu.Items.Add(WorkMenus.Entry(text.Work_LinkPage, LucideIconKind.FileText, () => PickFile(true)));
        TKCode.Arc.ContextMenu.SetMenu(Root, menu);
    }

    private void PickFile(bool page)
    {
        if (DataContext is not WorkspaceBoard { Details: not null } board)
            return;
        board.OpenSectionCommand.Execute("links");
        Dispatcher.UIThread.Post(() => DetailPane.PickFile(page));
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
        if (EditorDialog.Surface is { } surface)
        {
            surface.MaxWidth = 1000;
            surface.Width = expanded ? 1000 : 800;
        }
    }
}
