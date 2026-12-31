# Home Picker

Pick your survivor, then pick the home they live in: any of the four survivors' homes or the lighthouse. It works in story and endless mode.

**Home Picker is an alpha.** You can play in every home, but some things can still be wrong, like furniture in an odd spot or an event that doesn't fit the house. Back up your saves before you start, and please tell me what you find.

In Survival Log each survivor always lives in their own home, and the lighthouse is only for its challenge. With Home Picker the Veteran can move into the Warehouse, the Student can live at the lighthouse, and the run stays a normal run.

## Features

- **Pick your home after your survivor**: the start button on the character screen opens a second step with a picture of each home. The survivor's own home is picked first, so you can just press Start for a normal run.
- **Five homes**: the Wage Slave's home, the Student's home, the Warehouse, the Veteran's barracks and the lighthouse. All four survivors can live in any of them.
- **Story and endless**: it works in both. In story mode you move in right after the tutorial, and your later loops start in the same home.
- **The lighthouse without its challenge**: no 50 day goal, no penalties and no station to repair. It is a home like the others.
- **Normal events**: story events, quests, visitors, airdrops, sieges and endings. An event that needs furniture the home doesn't have uses the closest piece that is there.
- **Your survivor brings their own things**: the furniture their events need is set up in the new home, like the Student's radio, the Warehouse Manager's cabinets, and the RV and truck the Veteran rebuilds.
- **The house comes with its quests**: whoever lives there gets the quests and keys that open its rooms, floors and yard. The Warehouse quests have new lines for people who aren't the Warehouse Manager.
- **Trap spots at the lighthouse**: the game has none there. The mod adds 23, indoors, in the yard, on the terrace and in the basement.

Your other saves and the lighthouse challenge don't change. When the countdown of an endless run ends, the game keeps a copy you can start again from. Each home has its own copies, labeled with its name, so they never replace the ones from the survivor's own home.

Works in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations. The game has no French pack, so to get French, pick it in the Toolkit's `Language` setting. Spanish needs Exiled's Toolkit 0.53.1 or newer.

## Known issues and limits

- The home is picked when a run starts. A run you already have can't move.
- The tutorial of a story run plays in its usual place. You move to your home when it ends.
- The Kitten can't pick a home. His runs need their own map.
- You don't see the neighbors walking around outside in a picked home. Their walks are made for each survivor's own home. Their texts, gifts and quests work.
- Many event texts describe the survivor's own home, like the street or the house across from it. Most of them are the game's normal texts.
- The cutscene when the disaster starts is skipped in a picked home, because it shows the survivor's own home.
- The Student's greenhouse can be built and used in any home, but you only see the glasshouse in her own.
- The Veteran's missile truck takes up one building spot in the yard of the Wage Slave's and the Student's home.
- A picked home can't be shared for other players to visit. You can still visit theirs.

## Requirements

- Survival Log 1.3.26018. Built for this version. A game update can break it until the mod is updated. If that happens, no other home can be picked for a new run, and your lighthouse saves load as the lighthouse challenge until then.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- **Exiled's Toolkit** 0.53.0 or newer. Home Picker does not load without it.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73), to change the setting in game.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit: download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Download `HomePicker-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-HomePicker/releases/latest).
4. Extract the zip into the game folder. It holds a `BepInEx` folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
   `C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\HomePicker.dll`

## Uninstall

Get the saves with a picked home ready first. If you skip this, they load in the survivor's own home with the other home's furniture.

1. Turn on `UninstallPrep`, on the Mod Manager's Mods screen or in the config file.
2. Load each save with a picked home and save it. Traps you set at the lighthouse go back to your bag. Don't set new ones after that.
3. Quit the game and delete `HomePicker.dll` from the `BepInEx\plugins` folder.

A lighthouse save then loads as the lighthouse challenge, since that is the only way to live there without the mod. It doesn't get the 50 day goal or the handicaps. A save in another survivor's home goes on as that survivor, since each home belongs to one survivor without the mod. To go back to playing with the mod, turn `UninstallPrep` off, load the save and save it again. It is then your survivor in the picked home again.

Don't go back to an earlier day or an ending from before you got the save ready. Those copies aren't changed, and may load wrong without the mod.

The countdown copies of runs in a picked home aren't listed without the mod. They come back when you install it again.

For a clean slate, also delete `BepInEx\config\com.dev.survivallog.homepicker.cfg`, `BepInEx\home-picker.log` and `BepInEx\home-picker.log.1` if it is there.

## Configuration

The mod has one setting, `UninstallPrep`, in `BepInEx\config\com.dev.survivallog.homepicker.cfg`. The file is created the first time the game starts with the mod. See [CONFIG.md](CONFIG.md).

## Troubleshooting

Built against BepInEx `6.0.0-be.788`.

Check `BepInEx\LogOutput.log` for `===== Home Picker 0.2.0 started`. When you start a run in a picked home, the log says `new run ... starts in home`, and each time one loads, how many of the survivor's own pieces were set up. The homes are numbered: 1 is the Wage Slave's, 2 the Student's, 3 the Warehouse, 4 the Veteran's and 101 the lighthouse. The same lines are in `BepInEx\home-picker.log`, which survives restarts. Once it passes 1 MB, it is renamed to `home-picker.log.1` and a new one is started.

The start button doesn't open the home step? Look for `no other home can be picked` in the log. The lines above it say why.

## Feedback and bug reports

Found a bug, have an idea, or something feels off? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). When reporting a bug, attach `BepInEx\LogOutput.log` and `BepInEx\home-picker.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/HomePicker -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll` (0.53.0 or newer). The output DLL is at `src\HomePicker\bin\Release\HomePicker.dll`.

The tests need the same game files as the build, and the ones marked `GameBuild` also read the game's `GameAssembly.dll`:

```
dotnet test tests/HomePicker.Tests -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
