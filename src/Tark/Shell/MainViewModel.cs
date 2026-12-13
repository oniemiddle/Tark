using Tark.Application.DTOs;
using Tark.Navigation;
using Tark.Services;

namespace Tark.ViewModels;

public sealed class MainViewModel(PageHost pageHost, WorkspaceContext workspace) : ViewModelBase
{
    public PageHost PageHost { get; } = pageHost;
    public WorkspaceContext Workspace { get; } = workspace;

    public async Task InitializeAsync(StartupStateDto state, CancellationToken token = default)
    {
        await Workspace.InitializeAsync(state.Workspaces, state.LastWorkspaceId, token);
        if (PageHost.SidebarSections.Count == 0)
        {
            PageHost.SidebarSections.Add(new SidebarSectionViewModel
            {
                Children = [new SidebarItemViewModel(Strings.MainView_Home, "home")]
            });
        }
        if (PageHost.CurrentPage is null && !PageHost.NavigateTo("home"))
            throw new InvalidOperationException("The home page is not registered.");
    }
}
