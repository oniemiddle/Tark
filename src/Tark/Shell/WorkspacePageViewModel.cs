namespace Tark.ViewModels;

public sealed class WorkspacePageViewModel(WorkspaceBoard board) : ViewModelBase
{
    public WorkspaceBoard Board { get; } = board;
}
