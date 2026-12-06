using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Tark.Application.DTOs;

namespace Tark.ViewModels;

public partial class SetupViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string FirstWorkspace { get; set; } = string.Empty;

    [RelayCommand]
    private void Completed()
    {
        // TODO: 校验 FirstWorkspace 非空，并把向导第二步的 Lead 等字段纳入 SetupDto。
        OnCompleted?.Invoke(this, new SetupDto(FirstWorkspace));
    }

    public event EventHandler<SetupDto>? OnCompleted;
}
