using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Mediator;

using Microsoft.Extensions.Logging;

using Tark.Application.UseCases.Issues;
using Tark.Domain.Enums;

namespace Tark.ViewModels;

public enum WorkAction { Toggle, Move, Archive, Delete }

public sealed partial class WorkspaceBoard
{
    [ObservableProperty] public partial WorkRow? ActionRow { get; private set; }
    [ObservableProperty] public partial WorkflowState? NextState { get; set; }
    [ObservableProperty] public partial bool ConfirmingDelete { get; private set; }
    [ObservableProperty] public partial IObservable<string?>? ActionError { get; private set; }
    public IReadOnlyList<WorkflowState> ActionStates { get; private set; } = [];

    [RelayCommand]
    private void CloseActions()
    {
        if (ActionRow is not { } row)
            return;
        row.Actions = null;
        ActionRow = null;
        ActionError = null;
        ConfirmingDelete = false;
    }

    [RelayCommand]
    private void ToggleActions(WorkRow row)
    {
        if (ApplyActionCommand.IsRunning || EditorOpen)
            return;
        EditItemCommand.Cancel();
        var close = ActionRow == row;
        CloseActions();
        if (close)
            return;
        ActionRow = row;
        ActionStates = States.Where(s => s.ProjectId == row.Project.Id).ToArray();
        NextState = row.State;
        row.Actions = this;
    }

    [RelayCommand]
    private async Task ApplyActionAsync(WorkAction action, CancellationToken token)
    {
        if (ActionRow is not { } row || EditorOpen)
            return;
        ActionError = null;
        if (action == WorkAction.Delete && !ConfirmingDelete)
        {
            ConfirmingDelete = true;
            return;
        }
        var item = row.Item;
        if (action == WorkAction.Toggle && !ActionStates.Any(s => item.IsCompleted
            ? s.Group is StateGroup.Unstarted or StateGroup.Backlog : s.Group == StateGroup.Completed))
        {
            ActionError = Strings.Work_MissingState;
            return;
        }
        IRequest<bool>? command = action switch
        {
            WorkAction.Toggle when item.IsCompleted => new ReopenIssueCommand(item.Id),
            WorkAction.Toggle => new CompleteIssueCommand(item.Id),
            WorkAction.Move when NextState?.ProjectId == item.ProjectId => new MoveIssueStateCommand(item.Id, NextState.Id),
            WorkAction.Archive when item.IsArchived => new UnarchiveIssueCommand(item.Id),
            WorkAction.Archive => new ArchiveIssueCommand(item.Id),
            WorkAction.Delete => new DeleteIssueCommand(item.Id),
            _ => null
        };
        if (command is null)
            return;
        try
        {
            var saved = await _dispatcher.SendAsync(command, token);
            if (token.IsCancellationRequested)
                return;
            if (saved)
                await RefreshCommand.ExecuteAsync(null);
            else if (ActionRow == row)
                ActionError = Strings.Work_ActionFailed;
        }
        catch (Exception error)
        {
            if (token.IsCancellationRequested)
                return;
            _logger.LogWarning(error, "Failed to apply {Action} to {IssueId}.", action, item.Id);
            if (ActionRow == row)
                ActionError = Strings.Work_ActionFailed;
        }
    }
}
