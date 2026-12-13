using CommunityToolkit.Mvvm.ComponentModel;

using Tark.Localization;

namespace Tark.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public virtual void Activate(CancellationToken lifetime) { }

    public virtual void Deactivate() { }

    public static LanguageManager Strings => LanguageManager.Instance;
}
