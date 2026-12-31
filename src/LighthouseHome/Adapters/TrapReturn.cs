using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Game;
using GameCore.HotUpdate.Battle.Logic;
using LighthouseHome.Core;

namespace LighthouseHome.Adapters;

/// <summary>
/// Without this mod the game doesn't know <see cref="TrapSpots"/>, and a trap left on one would stand far away from the
/// house. While UninstallPrep is on, those traps are taken down when a save loads. The trap, its bait and its catch go
/// back to the player, the way the game hands back a trap that has no spot.
/// </summary>
internal static class TrapReturn
{
    private static readonly HashSet<string> OurSpots = TrapSpots.All.Select(spot => spot.Name).ToHashSet();
    private static PatchKit _hooks = null!;
    private static Action<string> _log = _ => { };
    private static bool _isDue;

    public static void Apply(PatchKit hooks, Action<string> log)
    {
        _hooks = hooks;
        _log = log;
        hooks.Patch(typeof(TrapReturn), typeof(TrapManager), "LoadGame", postfix: nameof(AfterTrapsLoad), consequence: "take down the traps at the lighthouse yourself before you remove this mod");
    }

    /// <summary>Has the traps taken down on the next frame. The bag and the floor may not be loaded yet right now.</summary>
    public static void Ask() => _isDue = true;

    public static void Tick()
    {
        if (!_isDue) return;

        _isDue = false;

        try
        {
            if (UninstallPrep.IsOn && LighthouseSaves.IsOpenNormalRun()) TakeDown();
        }
        catch (Exception ex)
        {
            _hooks.Fail("taking down the traps at the lighthouse", ex);
        }
    }

    private static void AfterTrapsLoad() => Ask();

    private static void TakeDown()
    {
        if (GameSingleton.Existing<BattleLogicWorld>()?._TrapManager is not { _placedTraps: { } placed } traps) return;

        var ours = new List<PlacedTrap>();

        foreach (var trap in placed.Values)
        {
            if (trap != null && OurSpots.Contains(trap.SlotNodeName)) ours.Add(trap);
        }

        foreach (var trap in ours)
        {
            traps.RefundStackedTrapOnLoad(trap);
            traps.RemoveTrap(trap.InstanceId);
        }

        if (ours.Count > 0) _log($"took down {ours.Count} traps, so the save works without this mod");
    }
}
