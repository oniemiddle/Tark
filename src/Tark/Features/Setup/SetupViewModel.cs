using System.ComponentModel.DataAnnotations;

using CommunityToolkit.Mvvm.ComponentModel;

using Tark.Application.DTOs;
using Tark.Domain.Entities.Workspaces;
using Tark.Localization;

using static Tark.Localization.LocalizedText;

namespace Tark.ViewModels;

public partial class SetupViewModel : ObservableValidator
{
    private string? _duplicateSlug;

    public static LanguageManager Strings => LanguageManager.Instance;

    public SetupViewModel()
    {
        ValidateAllProperties();
    }

    [ObservableProperty, NotifyDataErrorInfo]
    [CustomValidation(typeof(SetupViewModel), nameof(ValidateWorkspace))]
    public partial string FirstWorkspace { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool SaveFailed { get; set; }

    public static ValidationResult? ValidateWorkspace(string? value, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new(Localize(Strings.Setup_Required, "Enter a workspace name."));

        if (value.Trim().Length > Workspace.MaxSlugLength)
            return new(Localize(Strings.Setup_TooLong, $"Use at most {Workspace.MaxSlugLength} characters."));

        var model = (SetupViewModel)context.ObjectInstance;
        if (model._duplicateSlug == Workspace.NormalizeSlug(value))
            return new(Localize(Strings.Setup_Duplicate, "This workspace name is already taken."));

        return ValidationResult.Success;
    }

    public void ReportDuplicate(string slug)
    {
        _duplicateSlug = slug;
        ValidateProperty(FirstWorkspace, nameof(FirstWorkspace));
    }

    public SetupDto GetSetup() => new(FirstWorkspace.Trim());
}
