using ExiledToolkit.Kit;

namespace HomePicker.Core;

public static class CopyTexts
{
    /// <summary>A countdown copy's label, written like the game writes a challenge's. {0} is the home and {1} the game's "Latest" or "Locked".</summary>
    public static readonly Phrase Label = new("{0} \u00b7 {1}", "{0} \u00b7 {1}");
}
