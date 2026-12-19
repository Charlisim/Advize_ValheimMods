# Advize_ValheimMods (mixed-server fork)

**English** | [Español](README.es.md)

Fork of [Advize's Valheim mods](https://github.com/AdvizeGH/Advize_ValheimMods). This fork only changes **PlantEverything** and **PlantEasily**. The other mods in the repository are the same as upstream.

The goal of the fork is to make both mods usable on a dedicated server where **not every player runs mods**. Players who install nothing can join and play normally.

## Download and install

1. Install [BepInEx for Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).
2. Download the DLLs from the [latest release](https://github.com/Charlisim/Advize_ValheimMods/releases/latest).
3. Copy each DLL into `Valheim/BepInEx/plugins/`. A subfolder is fine.
4. Start the game. The config files are created in `Valheim/BepInEx/config/`.

| Mod | DLL | Where to install it |
| --- | --- | --- |
| PlantEverything 1.21.4 | `Advize_PlantEverything.dll` | On the server and on every client that wants to plant the new pieces |
| PlantEasily 2.3.1 | `Advize_PlantEasily.dll` | Only on the client of whoever wants to use it |

## PlantEasily

Lets you plant in a grid with the cultivator, harvest an area at once and replant on harvest.

### Shortcuts

All of them work only **while holding the cultivator**, except area harvesting. You can change them in the `[Controls]` section of `advize.PlantEasily.cfg`.

| Action | Keyboard | Gamepad | Setting |
| --- | --- | --- | --- |
| More grid columns | `Right Ctrl` + `→` | `LB` + D-pad right | `KeyboardModifierKey`, `IncreaseXKey` |
| Fewer columns | `Right Ctrl` + `←` | `LB` + D-pad left | `DecreaseXKey` |
| More rows | `Right Ctrl` + `↑` | `LB` + D-pad up | `IncreaseYKey` |
| Fewer rows | `Right Ctrl` + `↓` | `LB` + D-pad down | `DecreaseYKey` |
| Turn the mod on or off | `F8` | | `EnableModKey` |
| Turn grid snapping on or off | `F10` | | `EnableSnappingKey` |
| Turn replant on harvest on or off | `F6` | | `ToggleAutoReplantKey` |
| Harvest everything around you | `Left Shift` + `E` | alternate key + use | `KeyboardHarvestModifierKey` |

`LB` is `JoystickButton4`, which you change with `GamepadModifierKey`. `E` is the game's use key.

### How the grid works

- The grid starts at 2 rows by 2 columns. The `Rows` and `Columns` settings in `[General]` store the size.
- The game shows the silhouette of everything that will be planted before you place it.
- Every plant costs its materials, stamina and cultivator durability, the same as planting it by hand.
- `MaxConcurrentPlacements` limits how many pieces are placed at once. The default is 500.
- The area harvest radius is `HarvestRadius`. The default is 3 meters.

## PlantEverything

Adds berries, mushrooms, flowers, trees and other resources the game does not let you plant to the cultivator. It has no keyboard shortcuts. The new pieces show up in the cultivator menu.

The config is in `advize.PlantEverything.cfg`. The server enforces its config on clients that have the mod.

## What this fork changes

### Servers with unmodded players

- **PlantEverything no longer lets you plant, by default, what breaks with unmodded players.** Ancient, Yggdrasil, autumn birch and ashwood saplings, branches and flint are disabled in `DisabledResourceNames`. Those pieces disappeared or did not grow when the zone was loaded by a player without the mod.
- **A player without the mod can pick** what someone else planted. They cannot plant the new pieces.

To allow one of those pieces again, remove it from `DisabledResourceNames` in the server config.

### Fixes

- PlantEverything no longer depends on the exact slot of an internal game variable when growing trees. A game update could break it more easily before.
- PlantEasily forgets the intent to replant a crop after 5 seconds. Before, it could replant a different one much later.
- PlantEasily no longer leaves the cultivator durability below zero.

## Building on Linux

You need the .NET SDK and a Valheim install with BepInEx.

```bash
VALHEIM_INSTALL=/path/to/Valheim build-linux/build.sh
```

The DLLs end up in `build-linux/out/<Mod>/<Mod>.dll`.

## License

GPL-3.0, like upstream. All credit for the mods goes to [Advize](https://github.com/AdvizeGH).
