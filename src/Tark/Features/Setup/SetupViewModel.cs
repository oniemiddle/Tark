using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Tark.Application.DTOs;

namespace Tark.ViewModels;

public partial class SetupViewModel : ViewModelBase
{
    public IObservable<string?>? Error { get; init; }

    public bool HasError => Error is not null;

    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(CompletedCommand))]
    public partial string FirstWorkspace { get; set; } = string.Empty;

    private bool CanComplete() => !string.IsNullOrWhiteSpace(FirstWorkspace);

    [RelayCommand(CanExecute = nameof(CanComplete))]
    private void Completed()
    {
        if (!CanComplete()) return;
        OnCompleted?.Invoke(this, new SetupDto(FirstWorkspace.Trim()));
    }

    public event EventHandler<SetupDto>? OnCompleted;
}
