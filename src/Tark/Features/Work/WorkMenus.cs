using Tark.Localization;

using TKCode.Arc;
using TKCode.Arc.Icons.Lucide;

namespace Tark.Views;

internal static class WorkMenus
{
    internal static MenuEntry Entry(IObservable<string?> text, LucideIconKind icon, Action? action = null,
        string? shortcut = null, bool separator = false)
    {
        var entry = new MenuEntry
        {
            Icon = Lucide.Geometry(icon),
            Header = LocalizedText.Localize(text, ""),
            HasSeparatorBefore = separator,
            InputGestureText = shortcut
        };
        if (action is not null)
            entry.Click += (_, _) => action();
        return entry;
    }
}
