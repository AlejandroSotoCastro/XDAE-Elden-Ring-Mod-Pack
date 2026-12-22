# XDAE Elden Ring Mod Pack

Private mod pack for playing Elden Ring with Seamless Coop. Each playstyle is tied to one weapon and works only while that weapon is equipped, so every player can use their own build.

| Playstyle | Weapon | Status |
|---|---|---|
| Malenia | Hand of Malenia | Done: Malenia's attacks, idle, walk, run, sprint and rolls, on the Hand of Malenia only (based on the original author's mod, reworked 2026-12-21) |
| Black Knife Assassin | Black Knife dagger | Invisibility, Blade of Death and the crouched stance work in game. The assassin's walk, run, dodges and attacks are built but not tested in game yet. Moves: [docs/movesets.md](docs/movesets.md). Details: [docs/black-knife-plan.md](docs/black-knife-plan.md) |

**Param loading fixed (2026-12-21).** `mod/regulation.bin` is now upgraded to game 1.17.3, with row names stripped and its version set to 1.17.3.0035 (now 0042 after the Hand of Malenia and Black Knife changes), and the game applies its params. See "After every game update" and "Current status" in [docs/black-knife-plan.md](docs/black-knife-plan.md).

Merchant Kalé at the Church of Elleh sells both weapons for 1 rune each, one per save, so every player can pick a playstyle from the start (ShopLineupParam rows `100508` Black Knife and `100509` Hand of Malenia). Works in game since 2026-12-21. A merchant hides any item whose price is below the item's sell value, so both weapons' `sellValue` is set to 1 (selling one back gets you 1 rune). Each row also has a stock flag (`150080`, `150090`) and quantity 1, like every weapon merchants sell. Untested whether those two are needed.

Hand of Malenia animations (2026-12-21, tested in game): the original package gave Malenia's idle, walk, run and rolls to every weapon on the shared default animation sets (daggers, katanas and most others), because it replaced the game's shared files `c0000_a00_hi`, `c0000_a00_lo`, `c0000_a1x` and the shared `a00.tae`/`a10.tae`. Those files are no longer in the mod, so every other weapon moves like in the normal game. Instead, the Hand of Malenia has its own two animation sets:

- `a04` (one-handed) and `a17` (two-handed): `a04.tae`/`a17.tae` in `c0000.anibnd.dcx`, and the animations as `a004_*`/`a017_*` in `c0000_a6x.anibnd.dcx`. They hold the original author's idle, walk, run and roll entries, including his faster sprint timing (Malenia's sprint animation is slower than the normal one).
- EquipParamWeapon `9020000` (Hand of Malenia) has `wepmotionOneHandId` 4 and `wepmotionBothHandId` 17, so only the Hand uses those sets.
- `c0000.behbnd.dcx` (the behavior file) has `a004_*`/`a017_*` clips added next to the normal ones in the idle, walk, run, sprint and roll selectors. Without them the game only uses the new sets for the two-handed idle.
- Every roll weight (light, medium, heavy, over-weight) uses Malenia's rolls. The original package had no medium forward roll or over-weight rolls, so those reuse her light forward roll and her heavy rolls, timing included; the over-weight roll is therefore faster than the game's normal one.
- Her attacks are unchanged from the original package (set `a80`).

The scripts that build all this are in `tools/anim-sets/`. See "Animation versions" in [docs/black-knife-plan.md](docs/black-knife-plan.md) for how it was found.

## Updating from the original package (for the original author)

This repo replaces the mod folder you sent. Your old files must not be mixed in: if `c0000_a00_hi`, `c0000_a00_lo`, `c0000_a1x` or `c0000_a2x` (`.anibnd.dcx`) end up in the folder the game loads, every dagger and katana gets Malenia's idle and rolls again.

1. Back up your save folder, `%APPDATA%\EldenRing\<your Steam ID>`. The mod's params get stored in the save, so keep a copy from before.
2. Get this repo: ask Alec for access to the GitHub repo, then clone it (`git clone https://github.com/AlejandroSotoCastro/XDAE-Elden-Ring-Mod-Pack.git`) or download it as a ZIP. Put it anywhere, for example `C:\mods\XDAE-Elden-Ring-Mod-Pack`.
3. Check that your game is version 1.17.3 (the title screen shows it at the bottom right). If it's newer, see "After every game update" first.
4. In your Mod Engine 2 folder, edit `config_eldenring.toml` (keep a copy of yours first):
   - `mods`: set `path` to this repo's `mod` folder as an absolute path, with doubled backslashes, for example `path = "C:\\mods\\XDAE-Elden-Ring-Mod-Pack\\mod"`. Don't copy the repo's files into your old mod folder.
   - `external_dlls`: the path to Seamless Coop's `ersc.dll`. Keep what works for you now; if Seamless Coop is installed in the game folder, that's for example `"C:\\Program Files (x86)\\Steam\\steamapps\\common\\ELDEN RING\\Game\\SeamlessCoop\\ersc.dll"`.
5. Start the game with `launchmod_eldenring.bat` in the Mod Engine 2 folder.
6. Check it works: merchant Kalé at the Church of Elleh sells the Hand of Malenia and the Black Knife for 1 rune each. With the Hand equipped you should have Malenia's pose, run, rolls and attacks, one-handed and two-handed. With any other weapon, a dagger or Rivers of Blood for example, everything should look normal.
7. Only if you edit the mod: in Smithbox and DS Anim Studio 5, set the game folder to your own Elden Ring install and the project/mod folder to this repo's `mod` folder (see "Setup on each PC"). Commit and push after every working change, and tell Alec, since binary files can't be merged.

If the save says "game data is corrupted" or the game crashes at start, put your old `config_eldenring.toml` back and restore the save from step 1, then tell Alec.

## Layout

- `docs/movesets.md`: which button plays which animation, for both weapons
- `mod/`: the files Mod Engine 2 loads into the game.
  - `regulation.bin`: params, edited in Smithbox 3. Each PC creates its own Smithbox project on `mod/`; Smithbox keeps it in `mod/.smithbox/`, which isn't committed. `mod/project.json` is the original author's project from an older Smithbox and isn't used.
  - `chr/c0000*.anibnd.dcx`, `c0000.behbnd.dcx`: player animations and behavior, edited in DS Anim Studio 5 and with the scripts in `tools/anim-sets/` (the Hand of Malenia's sets and behavior clips). Its project files (`_DSAS_PROJECT.json`, `_DSAS_WORKSPACE.json`, `*.dsaproj`) hold each PC's own paths and aren't committed.
  - `action/script/c0000.hks`: the game's player script with one check changed, so the Black Knife has its own crouch R1. Remake it after every game update with `tools/anim-sets/crouchpatch.py`, or delete it to go back to the game's own.
  - `parts/wp_a_0101*.partsbnd.dcx`: the Black Knife's model with a longer hitbox.
  - `msg/engus/`: item and menu text.
- `merging-files/`: unpacked animation sources (TAE, HKX) and `EquipParamWeapon.CSV`, used to build the files in `mod/chr/`.
- `launcher/`: Mod Engine 2 config and launch script.
- `extras/c0000.anibnd.dcx`: from the original package, with the unedited `a00.tae`/`a10.tae`. The current `mod/chr/c0000.anibnd.dcx` is this file plus `a04.tae` and `a17.tae`.
- `tools/anim-sets/`: the scripts that built the Hand's animation sets and edited the params (see its README).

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
4. ~~Check the Malenia moveset in game~~ Done 2026-12-21: the Hand has Malenia's pose, run, rolls and attacks; other weapons are normal.

## After every game update

The game saves a copy of its own params in each save file and uses whichever is newer: that copy or the mod's `regulation.bin`. So after a game patch, the mod's params are silently ignored, with no error, until they are upgraded. Signs of it: the Kalé shop items are missing and the weapon effects don't work.

Fix it in Smithbox: open the Param Editor, open **View → Tool Window** (or follow the red "older than the current version" message), choose **Data: Param Upgrader** in the dropdown, click **Check for Conflicts**, then **Apply Upgrade**. It keeps every field we changed and takes the patch's values for the rest. Then, before testing:

1. **Strip the row names.** Smithbox writes a name into every row, and a `regulation.bin` much bigger than the game's makes saves fail to load with "game data is corrupted". Tools → Row Names has no strip option, so use the Param Editor's mass edit: `param .*: named && !name ^\[XDAE\]: Name: = ;`. Then save. The file should be about the size of the game's own (about 2.04 MB).
2. **Set the version above the game's.** On 2026-12-21 the mod's params only took effect with the version one above the game's (1.17.3.0035 against the game's 0034). It isn't confirmed that 0034 would fail. Smithbox can't set the version, but it keeps whatever version is in the file on disk when saving, so this only has to be done once per game update. The script that did it (`bump.py`, with `zv.py`) is in `C:\Users\Alec\Tools\_xdae-backups` on Alec's PC. It must repack exactly as Smithbox does (zstd level 15, window log 16, no content size in the frame, PKCS7 padding before encryption), or the game crashes at startup.
3. Test that a save loads and a param change shows in game before committing.

## Rules

- Back up the game's original `regulation.bin` before modding.
- Pull before editing and commit after every working change. Binary files can't be merged, so only one person edits `regulation.bin` or a given animation file at a time.
