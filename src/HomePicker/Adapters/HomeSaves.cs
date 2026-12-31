using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using HomePicker.Core;
using GameCounters = Il2CppSystem.Collections.Generic.Dictionary<string, int>;

namespace HomePicker.Adapters;

/// <summary>
/// Which saves live in a home picked with this mod, and which home. The mark is one counter in the save itself, so it
/// goes wherever the save goes: day snapshots, endless copies and Steam Cloud.
/// </summary>
internal static class HomeSaves
{
    private const string Marker = "lighthousehome.home";

    // Only in a file made ready for removing the mod: who the player really is, and their body's config id.
    private const string Survivor = "lighthousehome.survivor";
    private const string Body = "lighthousehome.body";

    // The game counts the challenge's 50 day win here and stops looking once it is set. A normal run never reads it.
    // It is written with the lighthouse's mark, so a save handed back to the game as a challenge is never "won" on the spot.
    private const string ChallengeOver = "beacon.end.stay";

    // One slot is enough: the game asks about the open save nearly every time. The kept object also keeps the
    // game's memory for it from being freed, so the same address is always the same save.
    private sealed record Seen(GameSaveData Save, IntPtr Pointer, int Home);

    private static volatile Seen? _seen;

    /// <summary>The save being played, or null in the menu.</summary>
    public static GameSaveData? Open => GameSingleton.Existing<GameSaveManager>()?._gameSave_k__BackingField;

    /// <summary>The home picked for this save, or 0. Asked many times a frame and from more than one thread, so it never throws.</summary>
    public static int HomeOf(IntPtr save)
    {
        if (_seen is { } seen && seen.Pointer == save) return seen.Home;
        if (save == IntPtr.Zero) return 0;

        try
        {
            return Look(new GameSaveData(save));
        }
        catch
        {
            return 0;
        }
    }

    public static int HomeOf(GameSaveData? save) => save == null ? 0 : HomeOf(save.Pointer);

    /// <summary>
    /// The picked home of a save that is played as a normal run, or 0. A lighthouse save that had to go back to being a
    /// challenge (see <see cref="RunShape"/>) gets nothing else from this mod, and neither does a survivor at home.
    /// </summary>
    public static int HomeInPlay(GameSaveData? save) =>
        HomeOf(save) is > 0 and var home && save!.ChallengeTargetId == RunShape.NoChallenge && home != save.PlayerSelectId ? home : 0;

    /// <summary>What the home checks need to know about a save, for when <see cref="GameChecks"/> isn't in place to ask.</summary>
    public static SaveFacts? FactsOf(GameSaveData? save) => save == null ? null : new SaveFacts(save.InitChapterId, save.ChallengeTargetId, save.PlayerSelectId, HomeInPlay(save));

    public static int OpenHome() => HomeInPlay(Open);

    public static bool IsOpenAtLighthouse() => OpenHome() == Homes.Lighthouse;

    public static void Mark(GameSaveData save, int home)
    {
        if (save.CurSave is not { } run) throw new InvalidOperationException("the new save has no run in it");

        Mark(run, home);
        Look(save);
    }

    /// <summary>
    /// The game starts each new life with a fresh run and moves the old one into the history. The mark has to be on
    /// the current one too, because day snapshots only keep that.
    /// </summary>
    public static void KeepMark(GameSaveData save)
    {
        if (Look(save) is > 0 and var home && save.CurSave is { } run && MarkIn(run) == 0) Mark(save, home);
    }

    /// <summary>
    /// When the tutorial ends, the game files an empty run away as the first life and starts a new one. Neither has
    /// the mark, so the filed one gets it, and <see cref="KeepMark"/> finds it there for the new one.
    /// </summary>
    public static void MarkFiledTutorial(GameSaveData save)
    {
        if (HomeOf(save) is > 0 and var home && save.History is { Count: > 0 } history && history[0] is { } filed) Mark(filed, home);
    }

    /// <summary>Sets one of the game's story tags in the save's current run.</summary>
    public static void AddTag(GameSaveData save, string tag)
    {
        if (save.CurSave is not { } run) return;

        run.TagSave ??= new TagSave();
        run.TagSave.CacheTagMap ??= new GameCounters();
        run.TagSave.IgnoreTagMap ??= new GameCounters();

        if (!run.TagSave.CacheTagMap.ContainsKey(tag)) run.TagSave.CacheTagMap[tag] = 1;
    }

    public static RunShape ShapeOf(GameSaveData save) => new(save.ChallengeTargetId, save.ChallengeSetupDone, save.PlayerSelectId);

    public static void SetShape(GameSaveData save, RunShape shape)
    {
        save.ChallengeTargetId = shape.ChallengeTarget;
        save.ChallengeSetupDone = shape.SetupDone;

        if (shape.ChallengeTarget == RunShape.NoChallenge) return;

        save.ChallengeDebuffLevels ??= new Il2CppSystem.Collections.Generic.Dictionary<int, int>();
        save.ChallengeAbilityIds ??= new Il2CppSystem.Collections.Generic.List<int>();
    }

    /// <summary>
    /// Makes the save one of another survivor, and notes who it really belongs to. Only for the moment it is written:
    /// <see cref="GiveBackSurvivor"/> undoes it.
    /// </summary>
    /// <returns>False when the save has nobody in it yet.</returns>
    public static bool LendTo(GameSaveData save, int survivor)
    {
        if (save.CurSave is not { LeadingRole: { } hero } run) return false;
        if (GameSingleton.Existing<ConfigManager>()?._Config_PlayerSelect_Dict is not { } players || !players.ContainsKey(survivor)) return false;

        run.GameCounterDict ??= new GameCounters();
        run.GameCounterDict[Survivor] = save.PlayerSelectId;
        run.GameCounterDict[Body] = hero.AgentConfigId;
        Become(save, hero, survivor, players[survivor]._PlayerConfigId_k__BackingField);

        return true;
    }

    /// <summary>Makes a save from <see cref="LendTo"/> its own survivor's again. Does nothing to any other save.</summary>
    /// <returns>Whether there was anything to give back.</returns>
    public static bool GiveBackSurvivor(GameSaveData save)
    {
        if (save.CurSave is not { LeadingRole: { } hero, GameCounterDict: { } counters }) return false;
        if (!counters.TryGetValue(Survivor, out var survivor) || !counters.TryGetValue(Body, out var body)) return false;

        Become(save, hero, survivor, body);
        counters.Remove(Survivor);
        counters.Remove(Body);

        return true;
    }

    private static void Become(GameSaveData save, AgentSave hero, int survivor, int body)
    {
        save.PlayerSelectId = survivor;
        save.InitPlayerId = body;
        hero.AgentConfigId = body;
    }

    private static void Mark(SaveChildData run, int home)
    {
        // A run that has only just been made can come without counters.
        run.GameCounterDict ??= new GameCounters();
        run.GameCounterDict[Marker] = Homes.MarkOf(home);

        if (home == Homes.Lighthouse) run.GameCounterDict[ChallengeOver] = 1;
    }

    /// <summary>Reads the mark from the save and remembers the answer.</summary>
    private static int Look(GameSaveData save)
    {
        var home = MarkIn(save);

        // A save that is still being made has no run yet and could be marked a moment later.
        if (home > 0 || save.CurSave != null) _seen = new Seen(save, save.Pointer, home);

        return home;
    }

    private static int MarkIn(GameSaveData save)
    {
        if (MarkIn(save.CurSave) is > 0 and var home) return home;
        if (save.History is not { } history) return 0;

        for (var i = history.Count - 1; i >= 0; i--)
        {
            if (MarkIn(history[i]) is > 0 and var earlier) return earlier;
        }

        return 0;
    }

    private static int MarkIn(SaveChildData? run) => run?.GameCounterDict is { } counters && counters.TryGetValue(Marker, out var mark) ? Homes.FromMark(mark) : 0;
}
