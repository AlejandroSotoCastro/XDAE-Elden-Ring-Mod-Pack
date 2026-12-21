# XDAE Elden Ring Mod Pack

Private mod pack for playing Elden Ring with Seamless Coop. Each playstyle is tied to one weapon and works only while that weapon is equipped, so every player can use their own build.

| Playstyle | Weapon | Status |
|---|---|---|
| Malenia | Hand of Malenia | Done (friend's original mod) |
| Black Knife Assassin | Black Knife dagger | Planned, see [docs/black-knife-plan.md](docs/black-knife-plan.md) |

## Layout

- `mod/`: the files Mod Engine 2 loads into the game.
  - `regulation.bin`: params, edited in Smithbox (`mod/project.json` is the Smithbox project).
  - `chr/c0000*.anibnd.dcx`, `c0000.behbnd.dcx`: player animations and behavior, edited in DS Anim Studio (`chr/_DSAS_PROJECT.json`).
  - `msg/engus/`: item and menu text.
- `merging-files/`: unpacked animation sources (TAE, HKX) and `EquipParamWeapon.CSV`, used to build the files in `mod/chr/`.
- `launcher/`: Mod Engine 2 config and launch script.
- `extras/c0000.anibnd.dcx`: a loose copy from the original package that differs from `mod/chr/`. Kept until we know whether it's needed.

`regulation.bin`, the `c0000` animation files and the `msg` files each exist once per mod, so every playstyle goes into these same files instead of a separate mod.

## Setup on each PC

1. Install Mod Engine 2 and Seamless Coop (not stored here).
2. Copy `launcher/config_eldenring.toml` and `launchmod_eldenring.bat` into the Mod Engine 2 folder.
3. In the config, set `mods` to this repo's `mod` folder as an absolute path, for example `"C:\\mods\\XDAE-Elden-Ring-Mod-Pack\\mod"`.
4. In Smithbox and DS Anim Studio, point the game folder at your own Elden Ring install. The project files still have the original author's `E:\` paths.
5. Launch with `launchmod_eldenring.bat`. This runs offline with Easy Anti-Cheat off.

All co-op players must run the same commit.

### Alec's PC (checked 2026-12-21)

| Item | State |
|---|---|
| Elden Ring | Steam, build 25827938, with Shadow of the Erdtree. Game folder: `C:\Program Files (x86)\Steam\steamapps\common\ELDEN RING\Game` |
| Seamless Coop | v1.9.9, installed in the game folder (`Game\SeamlessCoop\ersc.dll`, launched with `ersc_launcher.exe`) |
| `regulation.bin` | The game's original (dated 2026-10-21, same as the last game update). Backed up as `Game\regulation.bin.original-25827938` (SHA-256 `B8CDAB84…63870E`). |
| Mod Engine 2 | Not installed |
| Smithbox | Not installed |
| DS Anim Studio | Not installed |
| This repo | `C:\Users\Alec\Desktop\COMPARTIDAS\Proyectos\Programming\XDAE-Elden-Ring-Mod-Pack` |

Still to do on this PC:

1. ~~Back up `Game\regulation.bin`~~ Done.
2. Install Mod Engine 2 and copy the two `launcher/` files into its folder.
3. Seamless Coop lives in the game folder, not next to Mod Engine 2, so `external_dlls = [ "SeamlessCoop/ersc.dll" ]` won't find it. Either copy the `SeamlessCoop` folder into the Mod Engine 2 folder, or use the absolute path `"C:\\Program Files (x86)\\Steam\\steamapps\\common\\ELDEN RING\\Game\\SeamlessCoop\\ersc.dll"` in your local copy of the config.
4. Set `mods` to `"C:\\Users\\Alec\\Desktop\\COMPARTIDAS\\Proyectos\\Programming\\XDAE-Elden-Ring-Mod-Pack\\mod"`.
5. Install Smithbox and DS Anim Studio and point them at the game folder above.

## Rules

- Back up the game's original `regulation.bin` before modding.
- Pull before editing and commit after every working change. Binary files can't be merged, so only one person edits `regulation.bin` or a given animation file at a time.
