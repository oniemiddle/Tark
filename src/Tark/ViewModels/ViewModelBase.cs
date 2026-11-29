using CommunityToolkit.Mvvm.ComponentModel;

using Tark.Localization;

namespace Tark.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public LanguageManager Strings => LanguageManager.Instance;
}
