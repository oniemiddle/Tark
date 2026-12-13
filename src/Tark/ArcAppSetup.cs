using Avalonia;

using TKCode.Arc;
using TKCode.Arc.Localization;

namespace Tark;

public static class ArcAppSetup
{
    public static AppBuilder UseArcApp(this AppBuilder builder) =>
         builder.UseArc(arc =>
         {
             arc.UseArcControls()
                .UseArcBlocks()
                .UseArcRichTextEditor()
                .WithTheme(theme => theme
                    .Appearance(ArcAppearance.System)
                    .Accent(ArcAccentPreset.Neutral)
                    .Compact()
                 );
             arc.UseArcSmoothScrolling();
             arc.UseLanguages(
                defaultLanguage: LanguageTags.ZhCN,
                supportedLanguages:
                [
                    LanguageTags.EnUS,
                    LanguageTags.ZhCN,
                    LanguageTags.ZhTW
                ]);
         });
}
