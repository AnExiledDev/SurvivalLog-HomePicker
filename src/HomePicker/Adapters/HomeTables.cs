using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using HomePicker.Core;
using Events = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_Event>;
using Conditions = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_ConditionSet>;
using Ints = Il2CppSystem.Collections.Generic.List<int>;
using Rows = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_GuidanceFurniture>;
using Spots = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_MapSlot>;
using Strings = Il2CppSystem.Collections.Generic.List<string>;
using TextKeys = Il2CppSystem.Collections.Generic.Dictionary<string, string>;
using Thoughts = Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_ThinkFloor>;

namespace HomePicker.Adapters;

/// <summary>
/// The game table changes a run in a picked home needs: the survivor's own pieces, furniture for events whose usual
/// piece isn't there, the quests and keys that open the house, and no cutscenes that show the old home. The lighthouse
/// also gets trap spots and a few lines of text. They are put in when one of our saves loads and taken out again for
/// any other save, so other runs never see them.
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

        if (HomeSaves.OpenHome() > 0) UseFor(HomeSaves.Open);
    }

    /// <summary>Makes the game's tables right for this save. Null is the menu.</summary>
    public static void UseFor(GameSaveData? save)
    {
        try
        {
            PutBack();

            // The tutorial (chapter 0) has a map of its own.
            if (HomeSaves.HomeInPlay(save) is not (> 0 and var home) || save!.InitChapterId < HomeRules.BeforeDisaster) return;
            if (GameSingleton.Existing<ConfigManager>() is not { } config) return;

            var character = save.PlayerSelectId;

            PlacePieces(config, home, character);

            if (home == Homes.Lighthouse)
            {
                AddTrapSpots(config);
                LetDockYardCount(config);
                ChangeTexts(config);
            }
            else
            {
                OpenTheHouse(config, home, character);
                GiveQuests(config, home, character);
            }

            var events = AddStandIns(config, home);

            ClearCutscenes(config);
            _log($"survivor {character} in home {home}: {Pieces.Of(home, character).Count()} own pieces, {events} events given furniture that is there");
        }
        catch (Exception ex)
        {
            _hooks.Fail("getting the game's tables ready for a picked home", ex);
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
                _hooks.Fail("taking a change for a picked home back out of the game's tables", ex);
            }
        }

        _undo.Clear();
    }

    private static void PlacePieces(ConfigManager config, int home, int character)
    {
        if (config._Config_GuidanceFurniture_Dict is not { } rows) throw new InvalidOperationException("the table of starting furniture is not loaded");

        var added = new List<int>();

        foreach (var piece in Pieces.Of(home, character))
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

        foreach (var swap in Pieces.Swaps.Where(swap => swap.Home == home && swap.Character == character))
        {
            if (!rows.ContainsKey(swap.Row)) continue;

            var row = rows[swap.Row];
            var stock = row._FurnitureId_k__BackingField;

            row._FurnitureId_k__BackingField = swap.FurnitureId;
            _undo.Add(() => row._FurnitureId_k__BackingField = stock);
        }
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
        Set(row, nameof(row.PlayerSelectId), piece.Home);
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

    /// <summary>What only works for the survivor whose home it is, made to work for the one who lives there now.</summary>
    private static void OpenTheHouse(ConfigManager config, int home, int character)
    {
        if (config._Config_GuidanceFurniture_Dict is { } pieces)
        {
            foreach (var key in HomeChanges.KeysFor(home)) PutIn(pieces, key, character);
        }

        if (config._Config_Furniture_Dict is { } furniture)
        {
            foreach (var use in HomeChanges.UsesFor(home))
            {
                if (!furniture.ContainsKey(use.FurnitureId)) continue;

                var row = furniture[use.FurnitureId];
                var stock = row._FurnitureFunc_k__BackingField;

                row._FurnitureFunc_k__BackingField = RowFields.ToList(use.Functions);
                _undo.Add(() => row._FurnitureFunc_k__BackingField = stock);
            }
        }

        if (config._Config_MapSlot_Dict is { } spots)
        {
            foreach (var covered in Pieces.Covered.Where(covered => covered.Home == home && covered.Character == character)) Close(spots, covered.Spot);
        }

        if (config._Config_ThinkFloor_Dict is { } thoughts) SwapFloorThoughts(thoughts, home == Homes.Veteran);
    }

    private static void PutIn(Rows rows, HomeKey key, int character)
    {
        if (!rows.ContainsKey(key.Row))
        {
            _log($"the game no longer has starting furniture {key.Row}, so key {key.Item} is missing");

            return;
        }

        var row = rows[key.Row];
        var list = key.ForSurvivor ? $"_P{character}" : "";
        var (items, counts) = ("ItemIdList" + list, "ItemCountList" + list);
        var (stockItems, stockCounts) = (RowFields.GetInts(row, items), RowFields.GetInts(row, counts));
        var had = stockItems == null ? Array.Empty<int>() : ToArray(stockItems);

        if (had.Contains(key.Item)) return;

        // The game counts 1 for every item past the end of the list of counts.
        var hadCounts = Enumerable.Range(0, had.Length).Select(i => stockCounts != null && i < stockCounts.Count ? stockCounts[i] : 1);

        Set(row, items, had.Append(key.Item).ToArray());
        Set(row, counts, hadCounts.Append(1).ToArray());
        _undo.Add(() =>
        {
            RowFields.SetInts(row, items, stockItems);
            RowFields.SetInts(row, counts, stockCounts);
        });
    }

    private static void Close(Spots spots, string name)
    {
        foreach (var row in spots.Values)
        {
            if (row._Name_k__BackingField != name || !row._IsOpen_k__BackingField) continue;

            row._IsOpen_k__BackingField = false;
            _undo.Add(() => row._IsOpen_k__BackingField = true);
        }
    }

    // What the survivor thinks on seeing the second floor for the first time. One line is for the Veteran's barracks
    // and the other for the houses, so go by the home and not by who it is.
    private const int HouseThought = 101;
    private const int BarracksThought = 104;

    private static void SwapFloorThoughts(Thoughts thoughts, bool isBarracks)
    {
        foreach (var id in new[] { HouseThought, BarracksThought })
        {
            if (!thoughts.ContainsKey(id)) continue;

            var row = thoughts[id];
            var stock = row._PlayerSelectId_k__BackingField;

            row._PlayerSelectId_k__BackingField = RowFields.ToList(id == BarracksThought == isBarracks ? Everybody : Nobody);
            _undo.Add(() => row._PlayerSelectId_k__BackingField = stock);
        }
    }

    private static readonly int[] Everybody = { Homes.WageSlave, Homes.Student, Homes.WarehouseManager, Homes.Veteran };
    private static readonly int[] Nobody = { 0 };

    /// <summary>Hands the house's quests to the survivor who lives there now. <see cref="HomeHooks"/> keeps the other homes' quests away.</summary>
    private static void GiveQuests(ConfigManager config, int home, int character)
    {
        if (config._Config_Event_Dict is not { } events) return;

        foreach (var id in HomeEvents.QuestsFor(home, character))
        {
            if (!events.ContainsKey(id) || events[id]._PlayerSelectId_k__BackingField is not { } stock || stock.Contains(character)) continue;

            var row = events[id];

            row._PlayerSelectId_k__BackingField = RowFields.ToList(ToArray(stock).Append(character).ToArray());
            _undo.Add(() => row._PlayerSelectId_k__BackingField = stock);
        }

        if (HomeEvents.EarlyYardQuest(home, character) is > 0 and var yard && events.ContainsKey(yard))
        {
            var row = events[yard];
            var stock = row._DataMin_k__BackingField;

            row._DataMin_k__BackingField = HomeEvents.EarlyYardDay;
            _undo.Add(() => row._DataMin_k__BackingField = stock);
        }

        if (home == Homes.WarehouseManager) RewordQuests(config, events);
    }

    private static void RewordQuests(ConfigManager config, Events events)
    {
        if (GameText.Of(config) is not { } text) return;

        var lines = HomeTexts.WarehouseQuests.ToDictionary(line => line.GameKey);

        foreach (var line in lines.Values) text.Write(line.Key, line.Phrase);

        foreach (var id in HomeEvents.QuestsFor(Homes.WarehouseManager, 0))
        {
            if (!events.ContainsKey(id)) continue;

            var row = events[id];
            var (stock, stockEnd) = (row._EventDes_k__BackingField, row._EventDesTaskEnd_k__BackingField);

            if (stock != null && lines.TryGetValue(stock, out var line))
            {
                row._EventDes_k__BackingField = line.Key;
                _undo.Add(() => row._EventDes_k__BackingField = stock);
            }

            if (stockEnd != null && lines.TryGetValue(stockEnd, out var end))
            {
                row._EventDesTaskEnd_k__BackingField = end.Key;
                _undo.Add(() => row._EventDesTaskEnd_k__BackingField = stockEnd);
            }
        }
    }

    /// <returns>How many events got furniture they can happen at.</returns>
    private static int AddStandIns(ConfigManager config, int home)
    {
        if (config._Config_Event_Dict is not { } events || config._Config_GuidanceFurniture_Dict is not { } rows) return 0;

        var furniture = FurnitureAt(home, rows);
        var count = 0;

        foreach (var id in KeysOf(events))
        {
            var row = events[id];

            if (row?._FurnitureID_k__BackingField is not { Count: > 0 } stock) continue;

            var wanted = ToArray(stock);
            var standIns = StandIns.For(wanted, furniture);

            if (standIns.Count == 0) continue;

            // Always a new list, since rows can share one.
            row._FurnitureID_k__BackingField = RowFields.ToList(wanted.Concat(standIns).ToArray());
            _undo.Add(() => row._FurnitureID_k__BackingField = stock);
            count++;
        }

        if (config._Config_ConditionSet_Dict is { } conditions) AddStandIns(conditions, furniture);

        return count;
    }

    // Only conditions any one of the pieces is enough for, anywhere on the map.
    private static void AddStandIns(Conditions conditions, HashSet<int> furniture)
    {
        foreach (var row in conditions.Values)
        {
            if (row?._NeedFurnitureIds_k__BackingField is not { Count: > 0 } stock) continue;
            if (row._NeedFurnitureMode_k__BackingField != 0 || row._NeedFurnitureCountMin_k__BackingField > 1 || row._NeedFurnitureMapConfigId_k__BackingField != 0) continue;

            var wanted = ToArray(stock);
            var standIns = StandIns.For(wanted, furniture);

            if (standIns.Count == 0) continue;

            row._NeedFurnitureIds_k__BackingField = RowFields.ToList(wanted.Concat(standIns).ToArray());
            _undo.Add(() => row._NeedFurnitureIds_k__BackingField = stock);
        }
    }

    private static HashSet<int> FurnitureAt(int home, Rows rows)
    {
        var furniture = new HashSet<int> { AtTheDoor };

        foreach (var row in rows.Values)
        {
            if (row._PlayerSelectId_k__BackingField == home && row._IsShow_k__BackingField && row._ChapterType_k__BackingField is BothChapters or AfterDisasterOnly)
                furniture.Add(row._FurnitureId_k__BackingField);
        }

        return furniture;
    }

    // What events at the door of a normal home name. The game lets those happen at any home's front door.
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
