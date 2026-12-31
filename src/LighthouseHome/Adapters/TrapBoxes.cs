extern alias Unity;
using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate.Battle.Show;
using GameCore.Scripts;
using LighthouseHome.Core;
using Unity::UnityEngine;
using Object = Unity::UnityEngine.Object;

namespace LighthouseHome.Adapters;

/// <summary>
/// Puts a box on the floor for each of <see cref="TrapSpots"/>, so the player can see and click them while planning.
/// The game shows whatever stands under the map's BuildingPos when planning opens. Each box is a copy of one of the
/// map's building spot boxes, made the way the game copies them for shelves.
/// </summary>
internal static class TrapBoxes
{
    private const string Spots = "BuildingPos";
    private const string Box = "BuildingPos_Cube";

    private static PatchKit _hooks = null!;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;
        hooks.Patch(typeof(TrapBoxes), typeof(MapNodeSearch), "ShowBuildingPos", prefix: nameof(BeforeSpotsShow), consequence: "traps can't be set at the lighthouse");
    }

    private static void BeforeSpotsShow(MapNodeSearch __instance)
    {
        try
        {
            if (!LighthouseSaves.IsOpenNormalRun() || __instance.FindNode(Spots) is not { } root || root == null) return;

            AddTo(__instance, root.transform);
        }
        catch (Exception ex)
        {
            _hooks.Fail("adding the trap spots at the lighthouse", ex);
        }
    }

    private static void AddTo(MapNodeSearch map, Transform root)
    {
        Transform? template = null;

        foreach (var spot in TrapSpots.All)
        {
            if (root.Find(spot.Name) != null) continue;

            template ??= map.FindSubSlotCubeTemplate(root);

            if (template == null) throw new InvalidOperationException("the map has no building spot to copy");

            Add(root, template, spot);
        }
    }

    private static void Add(Transform root, Transform template, TrapSpot spot)
    {
        var node = new GameObject(spot.Name).transform;

        node.SetParent(root, false);
        node.SetPositionAndRotation(new Vector3(spot.X, spot.Y, spot.Z), Quaternion.identity);

        var box = Object.Instantiate(template.gameObject, node, false);

        // The game finds the box by this name, and a copy is called "BuildingPos_Cube(Clone)".
        box.name = Box;
        box.transform.localPosition = template.localPosition;
        box.transform.localRotation = template.localRotation;
        box.transform.localScale = template.localScale;
        box.SetActive(true);

        // The copy shares the first box's glow, and would blink along with it.
        foreach (var glow in box.GetComponentsInChildren<EmissionBreathe>(true)) MapNodeSearch.DetachBreathe(glow);
    }
}
