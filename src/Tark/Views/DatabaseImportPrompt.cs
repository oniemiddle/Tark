using Tark.Localization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Tark.Views;

internal static class DatabaseImportPrompt
{
    public static Task<bool> ShowAsync(string source, string destination)
    {
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var strings = LanguageManager.Instance;
        var cancel = new Button();
        var accept = new Button();
        cancel.Bind(Button.ContentProperty, strings.Import_Cancel);
        accept.Bind(Button.ContentProperty, strings.Import_Accept);
        var from = new TextBlock();
        var to = new TextBlock { TextWrapping = TextWrapping.Wrap };
        from.Bind(TextBlock.TextProperty, strings.Import_Source);
        to.Bind(TextBlock.TextProperty, strings.Import_Destination);
        var window = new Window
        {
            Title = "Tark",
            Width = 500,
            SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = new StackPanel
            {
                Margin = new Thickness(24),
                Spacing = 16,
                Children =
                {
                    from,
                    new TextBlock { Text = source, TextWrapping = TextWrapping.Wrap },
                    to,
                    new TextBlock { Text = destination, TextWrapping = TextWrapping.Wrap },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Spacing = 8,
                        Children = { cancel, accept }
                    }
                }
            }
        };
        bool approved = false;
        accept.Click += (_, _) => { approved = true; window.Close(); };
        cancel.Click += (_, _) => window.Close();
        window.Closed += (_, _) => completion.TrySetResult(approved);
        window.Show();
        return completion.Task;
    }
}
