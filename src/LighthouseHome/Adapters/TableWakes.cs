using System.Threading;
using ExiledToolkit.Game;
using GameCore.HotUpdate;

namespace LighthouseHome.Adapters;

/// <summary>
/// Counts the times the game loads its tables or makes a new text table, so <see cref="HomeTables"/> can put its
/// changes in again. ConfigManager.Initialize calls InitTowerWaveRewardTiers as its very last step, and
/// BuildCommunityMergedMap makes the text table for a translation the player picks. Never hook the MoveNext of an async
/// method for this: those are structs, and the hook runs the game's code on a copy.
/// </summary>
internal static class TableWakes
{
    private static int _count;

    /// <summary>How many times so far. Goes up from any thread.</summary>
    public static int Count => Volatile.Read(ref _count);

    public static void Apply(PatchKit hooks)
    {
        const string consequence = "after a language change, a lighthouse run shows a few lines of the challenge's text until the save is loaded again";

        hooks.Patch(typeof(TableWakes), typeof(ConfigManager), "InitTowerWaveRewardTiers", postfix: nameof(AfterLoad), consequence: consequence);

        hooks.Patch(typeof(TableWakes), typeof(ConfigManager), "BuildCommunityMergedMap", postfix: nameof(AfterLoad), consequence: consequence);
    }

    private static void AfterLoad() => Interlocked.Increment(ref _count);
}
