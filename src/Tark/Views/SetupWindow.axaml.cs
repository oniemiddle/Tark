using CommunityToolkit.Mvvm.Messaging;

using Tark.Navigation;
using Tark.ViewModels;

using TKCode.Arc;

namespace Tark.Views;

public partial class SetupWindow : ArcWindow, IViewFor<SetupViewModel>
{
    public SetupWindow()
    {
        InitializeComponent();
    }
}
