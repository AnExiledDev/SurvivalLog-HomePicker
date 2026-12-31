using ExiledToolkit.Kit;

namespace LighthouseHome.Core;

public static class CopyTexts
{
    /// <summary>A countdown copy's label, written like the game writes a challenge's. {0} is the game's "Latest" or "Locked".</summary>
    public static readonly Phrase Label = new("Lighthouse \u00b7 {0}", "灯塔 \u00b7 {0}");
}
