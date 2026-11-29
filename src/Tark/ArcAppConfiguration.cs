using Avalonia;

using TKCode.Arc;
using TKCode.Arc.Themes.Corners;

namespace Tark;

public static class ArcAppConfiguration
{
    public static AppBuilder UseArcApp(this AppBuilder builder) =>
         builder.UseArc(arc => arc
                .UseArcControls()
                .UseArcBlocks()
                .WithTheme(theme => theme
                    .Appearance(ArcAppearance.System)
                    .Accent(ArcAccentPreset.Neutral)
                    // .Corners(ArcCornerStyle.Scale(0.7))
                ));
}
