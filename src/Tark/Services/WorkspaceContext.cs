using CommunityToolkit.Mvvm.ComponentModel;
using Tark.Application.DTOs;
using Tark.Application.Interfaces;
using Tark.Application.UseCases.Workspaces;

namespace Tark.Services;

public sealed partial class WorkspaceContext(
    IUseCaseDispatcher dispatcher,
    SettingsService settings) : ObservableObject
{
    [ObservableProperty]
    public partial IReadOnlyList<WorkspaceDto> Workspaces { get; private set; } = [];

    [ObservableProperty]
    public partial WorkspaceDto? Current { get; set; }

    partial void OnCurrentChanged(WorkspaceDto? value)
    {
        if (value is not null)
            settings.LastWorkspace = value.Id;
    }

    public async Task InitializeAsync(CancellationToken token = default)
    {
        var items = await dispatcher.SendAsync(new GetWorkspacesQuery(), token);
        token.ThrowIfCancellationRequested();
        var last = settings.LastWorkspace;
        Workspaces = items;
        Current = items.FirstOrDefault(w => w.Id == last) ?? items.FirstOrDefault();
    }
}
