using Avalonia;
using Avalonia.Controls;

using R3;

using Tark.ViewModels;

using TKCode.Arc;

namespace Tark.Views;

public sealed class IssueDescriptionEditor : Decorator
{
    public static readonly StyledProperty<IssueDescription?> DocumentProperty =
        AvaloniaProperty.Register<IssueDescriptionEditor, IssueDescription?>(nameof(Document));

    public IssueDescription? Document
    {
        get => GetValue(DocumentProperty);
        set => SetValue(DocumentProperty, value);
    }

    public RichTextEditor? Editor => Child as RichTextEditor;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != DocumentProperty)
            return;

        // A fresh editor keeps undo history local to one work item.
        if (Document is not { } document)
        {
            Child = null;
            return;
        }

        var editor = new RichTextEditor
        {
            Profile = RichTextEditorProfile.Arc,
            Html = document.InitialHtml ?? string.Empty
        };
        _ = editor.Bind(RichTextEditor.PlaceholderProperty,
            ViewModelBase.Strings.Work_Describe.ToObservable().Select(text => text ?? "").AsSystemObservable());
        editor.ContentChanged += (_, args) => document.Changes = args.Value;
        Child = editor;
    }
}
