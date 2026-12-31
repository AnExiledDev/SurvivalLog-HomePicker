# Lighthouse Home settings

Settings live in `BepInEx\config\com.dev.survivallog.lighthousehome.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

Where you live isn't a setting. Pick `Own home` or `Lighthouse` on the character screen when you start a run.

## Uninstall

| Setting | Default | What it does |
| --- | --- | --- |
| `UninstallPrep` | `false` | Gets your lighthouse saves ready for removing the mod. While it is on, a lighthouse save is written as the lighthouse challenge, so it still loads at the lighthouse without the mod. |

To remove the mod: turn it on, load each lighthouse save, save it, quit the game, then remove the mod. Traps you set at the lighthouse go back to your bag when the save loads. Don't set new ones after that.

The save list shows a prepared save as a challenge. To keep playing with the mod, turn the setting off, load the save and save it again. It is then a normal run again.

Saves in your characters' own homes aren't touched.
