
using Avalonia;
using Avalonia.Controls;

using Tark.Navigation;
using Tark.ViewModels;

namespace Tark.Views;

public partial class MainView : UserControl, IViewFor<MainViewModel>
{
    public MainView()
    {
        InitializeComponent();
    }
}
