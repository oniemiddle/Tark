using Avalonia.Controls;

using Tark.Navigation;
using Tark.ViewModels;

namespace Tark.Pages;

public partial class WorkspacePage : UserControl, IPageFor<WorkspacePageViewModel>
{
    public static string PageKey => "workspace";

    public WorkspacePage() => InitializeComponent();
}
