using CommunityToolkit.Mvvm.ComponentModel;

using Microsoft.Extensions.Logging;

using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.UseCases.Workspaces;

namespace Tark.Services;

public sealed partial class WorkspaceContext(
    IUseCaseDispatcher dispatcher,
    ILogger<WorkspaceContext> logger) : ObservableObject
{
    [ObservableProperty]
    public partial IReadOnlyList<WorkspaceDto> Workspaces { get; private set; } = [];

    private bool _initializing;
    private WorkspaceDto? _current;
    public WorkspaceDto? Current
    {
        get => _current;
        set
        {
            if (value is not null && !_initializing && SetProperty(ref _current, value))
                PendingSave = SaveSelectionAsync(PendingSave, value.Id);
        }
    }

    public Task PendingSave { get; private set; } = Task.CompletedTask;

    private async Task SaveSelectionAsync(Task previous, Guid id)
    {
        // A slower write must not overwrite a later selection.
        await previous;
        try
        {
            await dispatcher.SendAsync(new SetLastWorkspaceCommand(id));
        }
        catch (Exception error)
        {
            logger.LogWarning(error, "Cannot save workspace selection {WorkspaceId}.", id);
        }
    }

    public async Task InitializeAsync(
        IReadOnlyList<WorkspaceDto> items, Guid? lastWorkspaceId, CancellationToken token = default)
    {
        await PendingSave.WaitAsync(token);
        var selected = items.FirstOrDefault(w => w.Id == lastWorkspaceId) ?? items.FirstOrDefault();
        if (selected?.Id != lastWorkspaceId)
            await dispatcher.SendAsync(new SetLastWorkspaceCommand(selected?.Id), token);

        token.ThrowIfCancellationRequested();
        // Rebinding ItemsSource may briefly select the first item.
        _initializing = true;
        try
        {
            Workspaces = items;
            SetProperty(ref _current, selected, nameof(Current));
        }
        finally
        {
            _initializing = false;
        }
    }
}
