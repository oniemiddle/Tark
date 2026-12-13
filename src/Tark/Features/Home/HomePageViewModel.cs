namespace Tark.ViewModels;

public sealed class HomePageViewModel(WorkspaceBoard board) : ViewModelBase
{
    public WorkspaceBoard Board { get; } = board;
}
