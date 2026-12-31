extern alias Unity;
using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate.Battle.Show;
using LighthouseHome.Core;
using Unity::UnityEngine;
using WayOutPoints = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<Unity::UnityEngine.Vector2>;

namespace LighthouseHome.Adapters;

/// <summary>
/// Moves the Veteran's two ending films to the lighthouse (<see cref="EndingFilms"/>). The game keeps their places in
/// static fields, so they are set right before a film starts: ours at the lighthouse, the game's anywhere else.
/// </summary>
internal static class EndingFilmPlaces
{
    private static PatchKit _hooks = null!;
    private static Vector3[]? _holdAtHisHome;
    private static (WayOutPoints Route, Vector3 Camera)? _leaveHisHome;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;
        hooks.Patch(typeof(EndingFilmPlaces), typeof(TimedPlaybackManager), "OnVetHoldEndingPlay", prefix: nameof(BeforeHold), consequence: "the Veteran's ending film where he stays shows empty sea at the lighthouse");
        hooks.Patch(typeof(EndingFilmPlaces), typeof(TimedPlaybackManager), "OnVetEvacDepartPlay", prefix: nameof(BeforeLeaving), consequence: "the Veteran's ending film where he drives off shows empty sea at the lighthouse");
    }

    private static void BeforeHold()
    {
        try
        {
            var home = _holdAtHisHome ??= ReadHold();

            WriteHold(LighthouseSaves.IsOpenNormalRun() ? Array.ConvertAll(home, AtLighthouse) : home);
        }
        catch (Exception ex)
        {
            _hooks.Fail("moving the Veteran's last stand to the lighthouse", ex);
        }
    }

    private static void BeforeLeaving()
    {
        try
        {
            var home = _leaveHisHome ??= (TimedPlaybackManager.VetEvacStage.Route, TimedPlaybackManager.VetEvacStage.CamPos);

            if (!LighthouseSaves.IsOpenNormalRun())
            {
                TimedPlaybackManager.VetEvacStage.Route = home.Route;
                TimedPlaybackManager.VetEvacStage.CamPos = home.Camera;

                return;
            }

            var route = new WayOutPoints(EndingFilms.WayOut.Count);

            for (var i = 0; i < route.Length; i++) route[i] = new Vector2(EndingFilms.WayOut[i].X, EndingFilms.WayOut[i].Z);

            TimedPlaybackManager.VetEvacStage.Route = route;
            TimedPlaybackManager.VetEvacStage.CamPos = ToVector(EndingFilms.WayOutCamera);
        }
        catch (Exception ex)
        {
            _hooks.Fail("moving the Veteran's drive off to the lighthouse", ex);
        }
    }

    private static Vector3[] ReadHold() => new[]
    {
        TimedPlaybackManager.VetHoldCamFrom,
        TimedPlaybackManager.VetHoldCamTo,
        TimedPlaybackManager.VetHoldAimFrom,
        TimedPlaybackManager.VetHoldAimTo,
        TimedPlaybackManager.VetHoldShot2CamFrom,
        TimedPlaybackManager.VetHoldShot2CamTo,
        TimedPlaybackManager.VetHoldShot2Aim,
        TimedPlaybackManager.VetHoldShot3CamTo,
        TimedPlaybackManager.VetHoldShot3Aim,
        TimedPlaybackManager.VetHoldHeroPos,
    };

    // Same order as ReadHold.
    private static void WriteHold(Vector3[] places)
    {
        TimedPlaybackManager.VetHoldCamFrom = places[0];
        TimedPlaybackManager.VetHoldCamTo = places[1];
        TimedPlaybackManager.VetHoldAimFrom = places[2];
        TimedPlaybackManager.VetHoldAimTo = places[3];
        TimedPlaybackManager.VetHoldShot2CamFrom = places[4];
        TimedPlaybackManager.VetHoldShot2CamTo = places[5];
        TimedPlaybackManager.VetHoldShot2Aim = places[6];
        TimedPlaybackManager.VetHoldShot3CamTo = places[7];
        TimedPlaybackManager.VetHoldShot3Aim = places[8];
        TimedPlaybackManager.VetHoldHeroPos = places[9];
    }

    private static Vector3 AtLighthouse(Vector3 atHisHome) => ToVector(EndingFilms.Hold(new Spot(atHisHome.x, atHisHome.y, atHisHome.z)));

    private static Vector3 ToVector(Spot spot) => new(spot.X, spot.Y, spot.Z);
}
