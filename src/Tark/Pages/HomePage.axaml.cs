using Avalonia.Controls;

using Tark.Navigation;
using Tark.ViewModels;

namespace Tark.Pages;

public partial class HomePage : UserControl, IViewFor<HomePageViewModel>
{
    public HomePage()
    {
        InitializeComponent();
    }
}
