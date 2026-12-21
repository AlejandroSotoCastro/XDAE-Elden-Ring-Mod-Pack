# XDAE Elden Ring Mod Pack

Private mod pack for playing Elden Ring with Seamless Coop. Each playstyle is tied to one weapon and works only while that weapon is equipped, so every player can use their own build.

| Playstyle | Weapon | Status |
|---|---|---|
| Malenia | Hand of Malenia | Done (friend's original mod) |
| Black Knife Assassin | Black Knife dagger | In progress: invisibility built, not yet tested. See [docs/black-knife-plan.md](docs/black-knife-plan.md) |

**Blocked (2026-12-21): the game currently ignores every param change in this mod.** The committed `mod/regulation.bin` is from game version 1.17.1, and the game (1.17.3) prefers the newer params stored in each save. Upgrading it in Smithbox 3.0 made the save fail to load ("game data is corrupted"). See "Current status" in [docs/black-knife-plan.md](docs/black-knife-plan.md).

Planned: Merchant Kalé at the Church of Elleh sells both weapons for 1 rune each, with unlimited stock, so every player can pick a playstyle from the start (ShopLineupParam rows `100508` Black Knife and `100509` Hand of Malenia). It isn't in the committed `regulation.bin` yet.

## Layout

- `mod/`: the files Mod Engine 2 loads into the game.
  - `regulation.bin`: params, edited in Smithbox 3. Each PC creates its own Smithbox project on `mod/`; Smithbox keeps it in `mod/.smithbox/`, which isn't committed. `mod/project.json` is the original author's project from an older Smithbox and isn't used.
  - `chr/c0000*.anibnd.dcx`, `c0000.behbnd.dcx`: player animations and behavior, edited in DS Anim Studio 5. Its project files (`_DSAS_PROJECT.json`, `_DSAS_WORKSPACE.json`, `*.dsaproj`) hold each PC's own paths and aren't committed.
  - `msg/engus/`: item and menu text.
- `merging-files/`: unpacked animation sources (TAE, HKX) and `EquipParamWeapon.CSV`, used to build the files in `mod/chr/`.
- `launcher/`: Mod Engine 2 config and launch script.
- `extras/c0000.anibnd.dcx`: a loose copy from the original package that differs from `mod/chr/`. Kept until we know whether it's needed.

`regulation.bin`, the `c0000` animation files and the `msg` files each exist once per mod, so every playstyle goes into these same files instead of a separate mod.

## Setup on each PC

1. Install Mod Engine 2 and Seamless Coop (not stored here).
2. Copy `launcher/config_eldenring.toml` and `launchmod_eldenring.bat` into the Mod Engine 2 folder.
3. In the config, set `mods` to this repo's `mod` folder as an absolute path, for example `"C:\\mods\\XDAE-Elden-Ring-Mod-Pack\\mod"`.
4. In Smithbox and DS Anim Studio 5, point the game folder at your own Elden Ring install and the mod/project folder at this repo's `mod`. DS Anim Studio 4.9.9 can't read the current game's `regulation.bin`; use 5.0, which needs the .NET 9 Desktop Runtime and `oo2core_6_win64.dll` copied from the game folder next to its exe. In DS Anim Studio, untick "Load UXM unpacked game files". Opening `c0000.anibnd.dcx` and saving without changes still rewrites it, so close without saving unless you edited something.
5. Launch with `launchmod_eldenring.bat`. This runs offline with Easy Anti-Cheat off.

All co-op players must run the same commit.

### Alec's PC (checked 2026-12-21)

| Item | State |
|---|---|
| Elden Ring | Steam, build 25827938, with Shadow of the Erdtree. Game folder: `C:\Program Files (x86)\Steam\steamapps\common\ELDEN RING\Game` |
| Seamless Coop | v1.9.9, installed in the game folder (`Game\SeamlessCoop\ersc.dll`) |
| `regulation.bin` | The game's original (dated 2026-10-21, same as the last game update). Backed up as `Game\regulation.bin.original-25827938` (SHA-256 `B8CDAB84…63870E`). |
| Mod Engine 2 | 2.1.0 in `C:\Users\Alec\Tools\ModEngine2` |
| Smithbox | 3.0.0 in `C:\Users\Alec\Tools\Smithbox` |
| DS Anim Studio | 5.0 RC6.1 in `C:\Users\Alec\Tools\DSAnimStudio5`. Needs the .NET 9 Desktop Runtime, and `oo2core_6_win64.dll` copied from the game folder next to the exe. Version 4.9.9 (in `Tools\DSAnimStudio`) can't read the current `regulation.bin` ("Unknown DCX format"), so don't use it. |
| This repo | `C:\Users\Alec\Desktop\COMPARTIDAS\Proyectos\Programming\XDAE-Elden-Ring-Mod-Pack` |

The Mod Engine 2 folder has the repo's `launcher/` files. Its local `config_eldenring.toml` uses absolute paths: `external_dlls` points at the Seamless Coop DLL in the game folder, and `mods` points at this repo's `mod` folder. The originals that came with Mod Engine 2 are kept as `*.orig`. If the repo's launcher config changes, copy it again and redo those two paths.

Desktop shortcuts:

- **Elden Ring - XDAE Mod Pack**: runs `launchmod_eldenring.bat` in the Mod Engine 2 folder. This is the one for playing the mod pack; Mod Engine 2 loads Seamless Coop itself.
- **ersc_launcher.exe - Shortcut**: plain Seamless Coop with no mods. Kept for playing unmodded.

Still to do on this PC:

1. ~~Point DS Anim Studio at the game folder~~ Done: game folder above, Mod Engine folder = this repo's `mod`, "Load UXM unpacked game files" off.
2. ~~Create the Smithbox project~~ Done: project folder = this repo's `mod`, data folder = the game folder above.
3. ~~Launch with the mod pack shortcut~~ Done 2026-12-21: Mod Engine 2 starts the game, Seamless Coop loads (Effigy of Malenia in the inventory), and the save loads.
4. Check the Malenia moveset in game once someone has the Hand of Malenia.

## After every game update

The game saves a copy of its own params in each save file and uses whichever is newer: that copy or the mod's `regulation.bin`. So after a game patch, the mod's params are silently ignored, with no error, until they are upgraded. Signs of it: the Kalé shop items are missing and the weapon effects don't work.

Fix it in Smithbox: open the Param Editor, open **View → Tool Window** (or follow the red "older than the current version" message), choose **Data: Param Upgrader** in the dropdown, click **Check for Conflicts**, then **Apply Upgrade**. It keeps every field we changed and takes the patch's values for the rest. **Warning:** on 2026-12-21 the file Smithbox 3.0 saved after this upgrade (1.17.1.1000 → 1.17.3.0034) made saves fail to load with "game data is corrupted", so it isn't committed. Test that a save loads before committing an upgraded `regulation.bin`.

## Rules

- Back up the game's original `regulation.bin` before modding.
- Pull before editing and commit after every working change. Binary files can't be merged, so only one person edits `regulation.bin` or a given animation file at a time.
