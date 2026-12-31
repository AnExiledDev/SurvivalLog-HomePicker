# Lighthouse Home

Live at the lighthouse in a normal run. Pick it as your home when you start a new game, with any of the four characters, in story or endless mode.

In Survival Log you can only live at the lighthouse in its challenge, which has its own goal and its own rules. Lighthouse Home makes it a home like the others: there is no 50 day goal and no signal station to repair, and the normal events, quests, visitors and endings come up there.

## Features

- **Pick your home on the character screen**: two buttons above the start button, `Own home` and `Lighthouse`. Own home is always picked first, so nothing changes until you click `Lighthouse`.
- **Story and endless**: both modes, and all four characters. In story mode your later loops start at the lighthouse too.
- **No challenge rules**: the goal, the win on day 50 and the challenge's penalties are gone. The signal station is there and works as a normal station.
- **Normal events**: story events, quests, visitors, texts from the neighbors, airdrops, sieges and endings. An event that needs something the lighthouse doesn't have uses the closest thing that is there.
- **Each character's own things**: the furniture their events need is set up at the lighthouse, like the Student's radio, the Veteran's plan board and camp radio, and the RV and truck he rebuilds in the yard. The Wage Slave and the Student can still lower their basket from a second floor window.
- **Trap spots**: the game has none at the lighthouse, so traps couldn't be set there. The mod adds 23, indoors, in the yard, on the terrace and in the basement.
- **Lines that fit**: the opening and a few event texts were written for a house on a street. They have new lines for the island, in English and Simplified Chinese.

Your other saves and the lighthouse challenge don't change. When the countdown of an endless run ends, the game keeps a copy you can start again from. Lighthouse runs get their own copies, labeled `Lighthouse`, so they never replace the ones from the character's own home.

## Known issues and limits

- The home is picked when a run starts. A run you already have can't move to the lighthouse.
- In story mode, a character's very first life plays in their own home, since that part is the tutorial. The lighthouse is home from the next loop on.
- The Kitten can't live there. His runs need his own map.
- Many event texts still mention the street or the neighbors across from you. They are the game's normal texts.
- The girl next door can't be seen at the lighthouse. Her texts, gifts and quests work.
- The Warehouse Manager's cold storage, huts and garage aren't at the lighthouse, so the quests that open them don't come up. Neither do the quests that open the second floor and the basement: at the lighthouse both are open once the disaster starts.
- The Student's greenhouse can be built and used, but you don't see the glasshouse on the terrace.
- A home at the lighthouse can't be shared for other players to visit. You can still visit theirs.

## Requirements

- Survival Log 1.3.26018. Built for this version. A game update can break it until the mod is updated. If that happens, the lighthouse can't be picked and your lighthouse saves load as the lighthouse challenge until then.
- The [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12), the BepInEx 6 (IL2CPP) build for the game.
- **Exiled's Toolkit** 0.53.0 or newer. Lighthouse Home does not load without it.
- Optional: [Mod Manager](https://www.nexusmods.com/survivallog/mods/73), to change the setting in game.

## Install

1. Install the [BepInEx Pack for Survival Log](https://www.nexusmods.com/survivallog/mods/12) (if no other mods were installed before, start the game once so BepInEx finishes setup, then quit).
2. Install Exiled's Toolkit: download `ExiledToolkit-x.y.z.zip` from [its latest release](https://github.com/AnExiledDev/SurvivalLog-ExiledToolkit/releases/latest) or from [Nexus Mods](https://www.nexusmods.com/survivallog/mods/61), and extract it into the game folder (the folder with `SurvivalLog.exe`).
3. Download `LighthouseHome-x.y.z.zip` from the [latest release](https://github.com/AnExiledDev/SurvivalLog-LighthouseHome/releases/latest).
4. Extract the zip into the game folder. It holds a `BepInEx` folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
   `C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\LighthouseHome.dll`

## Uninstall

Get your lighthouse saves ready first. If you skip this, they load in the character's own home with the lighthouse's furniture.

1. Turn on `UninstallPrep`, on the Mod Manager's Mods screen or in the config file.
2. Load each lighthouse save and save it. Traps you set at the lighthouse go back to your bag. Don't set new ones after that.
3. Quit the game and delete `LighthouseHome.dll` from the `BepInEx\plugins` folder.

Those saves then load as the lighthouse challenge, with its goal and rules, since that is the only way to live there without the mod. To go back to playing with the mod, turn `UninstallPrep` off, load the save and save it again.

The countdown copies of lighthouse runs aren't listed without the mod. They come back when you install it again.

For a clean slate, also delete `BepInEx\config\com.dev.survivallog.lighthousehome.cfg`, `BepInEx\lighthouse-home.log` and `BepInEx\lighthouse-home.log.1` if it is there.

## Configuration

The mod has one setting, `UninstallPrep`, in `BepInEx\config\com.dev.survivallog.lighthousehome.cfg`. The file is created the first time the game starts with the mod. See [CONFIG.md](CONFIG.md).

## Troubleshooting

Built against BepInEx `6.0.0-be.788`.

Check `BepInEx\LogOutput.log` for `===== Lighthouse Home 0.1.0 started`, followed by `the game's seven lighthouse checks now know about lighthouse homes`. When you start a run at the lighthouse, the log says `new run ... starts at the lighthouse`, and each time one loads, how many of the character's own pieces were set up. The same lines are in `BepInEx\lighthouse-home.log`, which survives restarts. Once it passes 1 MB, it is renamed to `lighthouse-home.log.1` and a new one is started.

No `Lighthouse` button on the character screen? Look for `the lighthouse can't be picked` in the log. The lines above it say why.

## Feedback and bug reports

Found a bug, have an idea, or something feels off? Come say hi in the [unofficial modding Discord for Survival Log](https://discord.gg/pDrQtqbZgb). When reporting a bug, attach `BepInEx\LogOutput.log` and `BepInEx\lighthouse-home.log`.

To reach me directly, message `exiled.dev` on Discord. You can find me in the [unofficial modding Discord](https://discord.gg/pDrQtqbZgb) and the [official Survival Log Discord](https://discord.gg/MZGg4gQAUe). I'm also on X as [@AnExiledDev](https://x.com/AnExiledDev).

## Build

This is a BepInEx 6 IL2CPP plugin. It compiles against BepInEx, the game's IL2CPP interop assemblies and Exiled's Toolkit, so a game install with BepInEx set up and started once is required. Those assemblies are not part of this repo. The .NET 8 SDK is required.

```
dotnet build src/LighthouseHome -c Release -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

`GameDir` is the game folder and `ToolkitDll` is a built `ExiledToolkit.dll` (0.53.0 or newer). The output DLL is at `src\LighthouseHome\bin\Release\LighthouseHome.dll`.

The tests need the same game files as the build, and the ones marked `GameBuild` also read the game's `GameAssembly.dll`:

```
dotnet test tests/LighthouseHome.Tests -p:GameDir="C:\path\to\Survival Log" -p:ToolkitDll="C:\path\to\ExiledToolkit.dll"
```

## License

MIT. Copyright (c) 2026 AnExiledDev. See [LICENSE](LICENSE).
