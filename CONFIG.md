# Home Picker settings

Settings live in `BepInEx\config\com.dev.survivallog.homepicker.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

Where you live isn't a setting. You pick it when you start a run, after you pick your survivor.

## Uninstall

| Setting | Default | What it does |
| --- | --- | --- |
| `UninstallPrep` | `false` | Gets your saves ready for removing the mod. While it is on, a lighthouse save is written as the lighthouse challenge, and a save in another survivor's home is written as that survivor. Both then load in the same home without the mod. |

To remove the mod: turn it on, load each save with a picked home, save it, quit the game, then remove the mod. Traps you set at the lighthouse go back to your bag when the save loads. Don't set new ones after that.

Don't go back to an earlier day or an ending from before you got the save ready. Those copies aren't changed, and may load wrong without the mod.

The save list shows a prepared lighthouse save as a challenge, and any other prepared save with the survivor whose home it is. To keep playing with the mod, turn the setting off, load the save and save it again. It is then your survivor's normal run again.

Saves in a survivor's own home aren't touched.
