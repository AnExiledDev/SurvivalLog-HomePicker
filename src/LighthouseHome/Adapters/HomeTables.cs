using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using LighthouseHome.Core;
using Events = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_Event>;
using Ints = Il2CppSystem.Collections.Generic.List<int>;
using Rows = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_GuidanceFurniture>;
using Strings = Il2CppSystem.Collections.Generic.List<string>;
using TextKeys = Il2CppSystem.Collections.Generic.Dictionary<string, string>;

namespace LighthouseHome.Adapters;

/// <summary>
/// The game table changes a lighthouse run needs: the character's own pieces, trap spots, furniture for events whose usual piece
/// isn't there, a few lines of text, and no cutscenes that show the old home. They are put in when one of our saves
/// loads and taken out again for any other save, so other runs never see them.
/// </summary>
internal static class HomeTables
{
    // Any key makes the game build its list of lighthouse lines. This one is always there.
    private const string AnyTextKey = "ConstantText_Text_UI_AwakeTips_E0";

    private static readonly List<Action> _undo = new();
    private static PatchKit _hooks = null!;
    private static Action<string> _log = _ => { };
    private static int _wakes;

    public static void Apply(PatchKit hooks, Action<string> log)
    {
        _hooks = hooks;
        _log = log;
        TableWakes.Apply(hooks);
    }

    /// <summary>Puts the changes in again after the game loaded its tables or its text afresh.</summary>
    public static void Tick()
    {
        var wakes = TableWakes.Count;

        if (_wakes == wakes) return;

        _wakes = wakes;

        if (LighthouseSaves.IsOpenNormalRun()) UseFor(LighthouseSaves.Open);
    }

    /// <summary>Makes the game's tables right for this save. Null is the menu.</summary>
    public static void UseFor(GameSaveData? save)
    {
        try
        {
            PutBack();

            if (GameSingleton.Existing<ConfigManager>() is not { } config || !LighthouseSaves.IsNormalRun(save)) return;

            var character = save!.PlayerSelectId;

            PlacePieces(config, character);
            AddTrapSpots(config);

            var events = AddStandIns(config);

            LetDockYardCount(config);
            ChangeTexts(config);
            ClearCutscenes(config);
            _log($"character {character} at the lighthouse: {Pieces.Of(character).Count()} own pieces, {events} events given furniture that is there");
        }
        catch (Exception ex)
        {
            _hooks.Fail("getting the game's tables ready for a lighthouse run", ex);
        }
    }

    // Every change adds the step that takes it back. A table the game has loaded afresh since simply gets the old
    // value written to rows nothing uses any more.
    private static void PutBack()
    {
        // Newest first, so a value that was changed twice ends up as the game had it.
        _undo.Reverse();

        foreach (var undo in _undo)
        {
            try
            {
                undo();
            }
            catch (Exception ex)
            {
                _hooks.Fail("taking a lighthouse change back out of the game's tables", ex);
            }
        }

        _undo.Clear();
    }

    private static void PlacePieces(ConfigManager config, int character)
    {
        if (config._Config_GuidanceFurniture_Dict is not { } rows) throw new InvalidOperationException("the table of starting furniture is not loaded");

        var added = new List<int>();

        foreach (var piece in Pieces.Of(character))
        {
            if (!rows.ContainsKey(piece.CopyOf))
            {
                _log($"the game no longer has starting furniture {piece.CopyOf}, so furniture {piece.FurnitureId} is missing");

                continue;
            }

            rows[piece.Id] = RowFor(piece, rows[piece.CopyOf]);
            added.Add(piece.Id);
        }

        _undo.Add(() => added.ForEach(id => rows.Remove(id)));
        Claims.AddedRows(Plugin.Guid, nameof(Config_GuidanceFurniture), added);
    }

    private static void AddTrapSpots(ConfigManager config)
    {
        if (config._Config_TrapSlot_Dict is not { } rows) throw new InvalidOperationException("the table of trap spots is not loaded");

        foreach (var spot in TrapSpots.All)
        {
            var row = new Config_TrapSlot();

            Set(row, nameof(row.ID), spot.Id);
            Set(row, nameof(row.Map_Id), spot.Map);
            Set(row, nameof(row.Room_Id), spot.Room);
            Set(row, nameof(row.Position), spot.Name);
            rows[spot.Id] = row;
        }

        _undo.Add(() =>
        {
            foreach (var spot in TrapSpots.All) rows.Remove(spot.Id);
        });
        Claims.AddedRows(Plugin.Guid, nameof(Config_TrapSlot), TrapSpots.All.Select(spot => spot.Id));
    }

    private static Config_GuidanceFurniture RowFor(Piece piece, Config_GuidanceFurniture stock)
    {
        var row = new Config_GuidanceFurniture();

        RowFields.CopyAll(stock, row);
        Set(row, nameof(row.ID), piece.Id);
        Set(row, nameof(row.PlayerSelectId), HomeRules.LighthouseHome);
        Set(row, nameof(row.PosType), piece.Placing);
        Set(row, nameof(row.PosPoint), piece.Point);
        Set(row, nameof(row.MapPointID), piece.Map);

        // One of the plants is hidden until a quest shows it in the character's own home.
        Set(row, nameof(row.IsShow), true);

        return row;
    }

    private static void Set(object row, string field, object value)
    {
        if (RowFields.Set(row, field, value) is { } problem) throw new InvalidOperationException(problem);
    }

    /// <returns>How many events got furniture they can happen at.</returns>
    private static int AddStandIns(ConfigManager config)
    {
        if (config._Config_Event_Dict is not { } events || config._Config_GuidanceFurniture_Dict is not { } rows) return 0;

        var home = FurnitureAtHome(rows);
        var count = 0;

        foreach (var id in KeysOf(events))
        {
            var row = events[id];

            if (row?._FurnitureID_k__BackingField is not { Count: > 0 } stock) continue;

            var wanted = ToArray(stock);
            var standIns = StandIns.For(wanted, home);

            if (standIns.Count == 0) continue;

            // Always a new list, since rows can share one.
            row._FurnitureID_k__BackingField = RowFields.ToList(wanted.Concat(standIns).ToArray());
            _undo.Add(() => row._FurnitureID_k__BackingField = stock);
            count++;
        }

        return count;
    }

    private static HashSet<int> FurnitureAtHome(Rows rows)
    {
        var home = new HashSet<int> { AtTheDoor };

        foreach (var row in rows.Values)
        {
            if (row._PlayerSelectId_k__BackingField == HomeRules.LighthouseHome && row._IsShow_k__BackingField && row._ChapterType_k__BackingField is BothChapters or AfterDisasterOnly)
                home.Add(row._FurnitureId_k__BackingField);
        }

        return home;
    }

    // What events at the door of a normal home name. The game lets those happen at the lighthouse's own front door.
    private const int AtTheDoor = 30000;
    private const int BothChapters = 1;
    private const int AfterDisasterOnly = 2;

    private static void LetDockYardCount(ConfigManager config)
    {
        if (config._Config_ConditionSet_Dict is not { } conditions || !conditions.ContainsKey(HomeEvents.YardCondition)) return;

        var row = conditions[HomeEvents.YardCondition];

        if (row._EventTagOr_k__BackingField is not { } stock || stock.Contains(HomeEvents.DockOpenTag)) return;

        var tags = new Strings();

        for (var i = 0; i < stock.Count; i++) tags.Add(stock[i]);

        tags.Add(HomeEvents.DockOpenTag);
        row._EventTagOr_k__BackingField = tags;
        _undo.Add(() => row._EventTagOr_k__BackingField = stock);
    }

    private static void ChangeTexts(ConfigManager config)
    {
        config.ToHomeTextKey(AnyTextKey);

        if (config._beaconTextKeys is not { } keys || GameText.Of(config) is not { } text) return;

        foreach (var key in HomeTexts.NormalLines)
        {
            if (!keys.ContainsKey(key)) continue;

            Restore(keys, key);
            keys.Remove(key);
        }

        foreach (var line in HomeTexts.Lines)
        {
            text.Write(line.Key, line.Phrase);
            Restore(keys, line.GameKey);
            keys[line.GameKey] = line.Key;
        }
    }

    private static void Restore(TextKeys keys, string key)
    {
        if (keys.TryGetValue(key, out var stock)) _undo.Add(() => keys[key] = stock);
        else _undo.Add(() => keys.Remove(key));
    }

    /// <summary>
    /// The opening and the Veteran's film of starting over show the character's old home, so they are left out. The
    /// disaster cutscene does too, but the game plays the Wage Slave's when a character has none, so only its video is
    /// cleared here, on every row, and <see cref="HomeHooks"/> skips the other kind.
    /// </summary>
    private static void ClearCutscenes(ConfigManager config)
    {
        if (config._Config_PlayerSelect_Dict is not { } players) return;

        foreach (var row in players.Values)
        {
            var (opening, openingTimeline, disaster, startOver) = (row._OpeningVideo_k__BackingField, row._OpeningTimelineName_k__BackingField, row._ZaibianVideo_k__BackingField, row._RebirthVideo_k__BackingField);

            row._OpeningVideo_k__BackingField = "";
            row._OpeningTimelineName_k__BackingField = "";
            row._ZaibianVideo_k__BackingField = "";
            row._RebirthVideo_k__BackingField = "";
            _undo.Add(() =>
            {
                row._OpeningVideo_k__BackingField = opening;
                row._OpeningTimelineName_k__BackingField = openingTimeline;
                row._ZaibianVideo_k__BackingField = disaster;
                row._RebirthVideo_k__BackingField = startOver;
            });
        }
    }

    private static List<int> KeysOf(Events events)
    {
        var ids = new List<int>(events.Count);

        foreach (var id in events.Keys) ids.Add(id);

        return ids;
    }

    private static int[] ToArray(Ints list)
    {
        var values = new int[list.Count];

        for (var i = 0; i < values.Length; i++) values[i] = list[i];

        return values;
    }
}
