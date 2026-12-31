extern alias Unity;
using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Show;
using HomePicker.Core;
using Unity::UnityEngine;

namespace HomePicker.Adapters;

/// <summary>
/// Adds the mod's own points to the map of the picked home (<see cref="Pieces.PointsOf"/>), and trap spots to the
/// lighthouse (<see cref="TrapSpots"/>). The game reads a map's points from a file with the scene, and
/// BattleShowWorld.Initialize runs after that and before any furniture is put down.
/// </summary>
internal static class HomePoints
{
    private static PatchKit _hooks = null!;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        const string noPoints = "the neighbor's basket and the Veteran's two wrecks stand in the wrong place in a picked home, and traps can't be set at the lighthouse";

        hooks.Patch(typeof(HomePoints), typeof(BattleShowWorld), "Initialize", prefix: nameof(BeforeWorldStarts), consequence: noPoints);
    }

    private static void BeforeWorldStarts(GameSaveData __0)
    {
        try
        {
            if (HomeSaves.HomeInPlay(__0) is not (> 0 and var home)) return;
            if (GameSingleton.Existing<ConfigManager>()?._customCache_k__BackingField?._MapConfig_k__BackingField is not { } map) return;
            if (map.NodeMap is not { } places || map.NodeRotationMap is not { } turns) return;

            foreach (var point in Pieces.PointsOf(home))
            {
                places[point.Name] = new Vector3(point.X, point.Y, point.Z);
                turns[point.Name] = Quaternion.Euler(0f, point.Yaw, 0f);
            }

            if (home != Homes.Lighthouse) return;
            if (map.BuildingNodeMap is not { } spots || map.BuildingNodeRotationMap is not { } spotTurns) return;

            foreach (var spot in TrapSpots.All)
            {
                spots[spot.Name] = new Vector3(spot.X, spot.Y, spot.Z);
                spotTurns[spot.Name] = Quaternion.identity;
            }
        }
        catch (Exception ex)
        {
            _hooks.Fail("adding points to the map of a picked home", ex);
        }
    }
}
