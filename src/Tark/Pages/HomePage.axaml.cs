using Avalonia.Controls;

using Tark.Navigation;
using Tark.ViewModels;

namespace Tark.Pages;

public partial class HomePage : UserControl, IPageFor<HomePageViewModel>
{
    public static AppPage PageKey => AppPage.Home;

    public HomePage()
    {
        InitializeComponent();
    }
}
