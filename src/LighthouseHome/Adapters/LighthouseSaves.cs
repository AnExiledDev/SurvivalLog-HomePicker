using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using LighthouseHome.Core;
using GameCounters = Il2CppSystem.Collections.Generic.Dictionary<string, int>;

namespace LighthouseHome.Adapters;

/// <summary>
/// Which saves live at the lighthouse. The mark is one counter in the save itself, so it goes wherever the save goes:
/// day snapshots, endless copies and Steam Cloud.
/// </summary>
internal static class LighthouseSaves
{
    private const string Marker = "lighthousehome.home";

    // The game counts the challenge's 50 day win here and stops looking once it is set. A normal run never reads it.
    // It is written with the mark, so a save handed back to the game as a challenge is never "won" on the spot.
    private const string ChallengeOver = "beacon.end.stay";

    // One slot is enough: the game asks about the open save nearly every time. The kept object also keeps the
    // game's memory for it from being freed, so the same address is always the same save.
    private sealed record Seen(GameSaveData Save, IntPtr Pointer, bool IsMarked);

    private static volatile Seen? _seen;

    /// <summary>The save being played, or null in the menu.</summary>
    public static GameSaveData? Open => GameSingleton.Existing<GameSaveManager>()?._gameSave_k__BackingField;

    /// <summary>Asked many times a frame and from more than one thread, so it never throws.</summary>
    public static bool IsOurs(IntPtr save)
    {
        if (_seen is { } seen && seen.Pointer == save) return seen.IsMarked;
        if (save == IntPtr.Zero) return false;

        try
        {
            return Look(new GameSaveData(save));
        }
        catch
        {
            return false;
        }
    }

    public static bool IsOurs(GameSaveData? save) => save != null && IsOurs(save.Pointer);

    /// <summary>
    /// One of ours, being played as a normal run. A save that had to go back to being a challenge
    /// (see <see cref="RunShape"/>) gets nothing else from this mod.
    /// </summary>
    public static bool IsNormalRun(GameSaveData? save) => IsOurs(save) && save!.ChallengeTargetId == RunShape.Normal.ChallengeTarget;

    public static bool IsOpenNormalRun() => IsNormalRun(Open);

    public static void Mark(GameSaveData save)
    {
        if (save.CurSave is not { } run) throw new InvalidOperationException("the new save has no run in it");

        // A run that has only just been made can come without counters.
        run.GameCounterDict ??= new GameCounters();
        run.GameCounterDict[Marker] = 1;
        run.GameCounterDict[ChallengeOver] = 1;
        Look(save);
    }

    /// <summary>
    /// The game starts each new life with a fresh run and moves the old one into the history. The mark has to be on
    /// the current one too, because day snapshots only keep that.
    /// </summary>
    public static void KeepMark(GameSaveData save)
    {
        if (Look(save) && save.CurSave is { } run && !HasMark(run)) Mark(save);
    }

    public static RunShape ShapeOf(GameSaveData save) => new(save.ChallengeTargetId, save.ChallengeSetupDone);

    public static void SetShape(GameSaveData save, RunShape shape)
    {
        save.ChallengeTargetId = shape.ChallengeTarget;
        save.ChallengeSetupDone = shape.SetupDone;

        if (shape.ChallengeTarget == RunShape.Normal.ChallengeTarget) return;

        save.ChallengeDebuffLevels ??= new Il2CppSystem.Collections.Generic.Dictionary<int, int>();
        save.ChallengeAbilityIds ??= new Il2CppSystem.Collections.Generic.List<int>();
    }

    /// <summary>Reads the mark from the save and remembers the answer.</summary>
    private static bool Look(GameSaveData save)
    {
        var isMarked = HasMark(save);

        // A save that is still being made has no run yet and could be marked a moment later.
        if (isMarked || save.CurSave != null) _seen = new Seen(save, save.Pointer, isMarked);

        return isMarked;
    }

    private static bool HasMark(GameSaveData save)
    {
        if (HasMark(save.CurSave)) return true;
        if (save.History is not { } history) return false;

        for (var i = 0; i < history.Count; i++)
        {
            if (HasMark(history[i])) return true;
        }

        return false;
    }

    private static bool HasMark(SaveChildData? run) => run?.GameCounterDict?.ContainsKey(Marker) == true;
}
