# Black Knife Assassin playstyle: plan

## Goal
Play as a Black Knife Assassin. Every ability is tied to the **Black Knife dagger** and works only while it is equipped. No other weapon changes, so other players keep their own builds (same approach as the Malenia playstyle on the Hand of Malenia).

## Where the work goes
Everything is added to the existing files in `mod/` (see README): `regulation.bin` for params, the `chr/c0000*` files for animations and behavior, and `msg/engus/` for text. No separate mod.

## Features, in build order
1. **Invisibility:** a SpEffect that stays on while the dagger is equipped (the weapon's resident SpEffect in EquipParamWeapon). Use Unseen Form or Assassin's Approach as the reference.
   - *Done, works in game (2026-12-21).* New SpEffect `1010100` "[XDAE] Black Knife - Unseen (resident)" is a copy of Unseen Form (`1467000`): see-through look (vfx `1467000`, stateInfo 8) and enemies spot you at 40% of the normal sight range. It also has silent footsteps from Assassin's Approach (`hearingSearchEnemyRate` 0). Its duration is -1 and the life-extend flags are off, so it lasts exactly as long as the dagger is equipped. The Black Knife (EquipParamWeapon `1010000`) has `residentSpEffectId` = `1010100`. Fall damage is unchanged.
2. **Blade of Death:** the dagger's existing skill. Tune damage, the max-HP reduction and the FP cost.
   - *Built 2026-12-21. Tested in game the same day: the max-HP cut works (Alec saw about 10% taken off the top; the change aims at 15%, not yet measured exactly).* FP cost 25 → 20 (SwordArtsParam `1036`). Projectile (Bullet `2580`, AtkParam_Pc `300101900`): flat dark damage 180 → 250. Melee slash (AtkParam_Pc `300101905`): damage correction 140% → 170% on every damage type. Max-HP cut 10% → 15% for 45 s: new SpEffect `1010110` "[XDAE] Black Knife - Blade of Death max HP cut" (a copy of `6865`), set as the bullet's `spEffectId1`. The original `6865` is left alone. All other rows changed here are used only by the Black Knife.
3. **Assassin dodges:** (a Nexus mod with this moveset, eldenring/mods/4828, was removed by its author, so it can't be used as a reference) move the Black Knife Assassin enemy's dodge and teleport animations onto the player, the same way the Malenia animations were (see `merging-files/` and `mod/chr/_DSAS_PROJECT.json`), and gate them to the dagger. This is the hardest part.
   - *Built 2026-12-22 on the Black Knife only. The crouched idle is tested in game; walk, run, dodges and attacks are not yet. Full move list in [movesets.md](movesets.md).* Movement uses the weapon's own base sets `a05`/`a18` (same method as the Hand's `a04`/`a17`). Attacks use a new attack set `a81`: EquipParamWeapon `spAtkcategory` 103 → 81, because 103 is shared with other weapons (`1150000`, `1160000`, `1510000` and their variants). Anything missing from `a81` falls back to the dagger set `a20`. Hit and recovery times come from the enemy's own TAE. Nothing is toned down for balance (Alec's call).

## First steps on the gaming PC
1. Back up the game's original `regulation.bin`.
2. Install Mod Engine 2, Seamless Coop, Smithbox and DS Anim Studio.
3. Follow the README setup, including changing the `E:\` game paths in `mod/project.json` and `mod/chr/_DSAS_PROJECT.json` to your install.
4. Launch once and check that the Malenia playstyle works before changing anything.
5. Start with feature 1.

## Current status (2026-12-21)

The mod's params now work in game: the invisibility shows when the Black Knife is equipped, and a test price change on Kalé's Crafting Kit showed up. `mod/regulation.bin` in the working tree has features 1 and 2 and the Kalé rows. It isn't committed yet.

How it was fixed (the README's "After every game update" has the steps):
1. The mod's file was 1.17.1 and the game is 1.17.3, so the game ignored the mod's params. Smithbox's Param Upgrader upgraded it with 0 conflicts.
2. The upgraded file made the save fail to load ("game data is corrupted"). The cause was its size: Smithbox writes row names into every param, which made it 2.54 MB against the game's 2.05 MB. Stripping the names with a mass edit brought it to 2.04 MB, and the save loaded.
3. The params still didn't take effect until the file's version was raised to 1.17.3.0035, one above the game's. It isn't confirmed that 0034 fails, because the test that showed no change at 0034 relied on the Kalé rows, which don't work anyway.
4. The earlier repack that crashed the game used the wrong zstd settings and zero padding. A repack with Smithbox's exact settings (level 15, window log 16, no content size in the frame, PKCS7 padding) is byte-for-byte identical to Smithbox's file.

Kalé's shop (fixed 2026-12-21): the two weapon rows didn't show because a merchant hides any item priced below the item's `sellValue` (the Black Knife's was 100 and the Hand of Malenia's 1,000, against a price of 1). Both `sellValue`s are now 1. On the way there the rows also got stock flags (`150080`, `150090`, following Kalé's pattern of row → flag) and quantity 1, like every weapon merchants sell. Untested whether those two changes are needed. Kalé's shop opens rows 100500–100524 (talk script `t800006000`, machine x51).

Still open:
- Row names were stripped from every param except our `[XDAE]` rows. To get names back for editing, use Tools → Row Names → Import, then strip them again before saving.
- Check whether the Blade of Death max-HP cut is 15% (as set) or still 10%.
- Feature 3: the enemy is character `c2100` (ChrModelParam 2100). Its animations are in `chr/c2100.anibnd.dcx` in the game's archives and have to be exported (Smithbox File Browser). Rolls are shared per weapon category (the Black Knife shares category 20 with 142 daggers), but the behavior file can give one weapon its own rolls (solved 2026-12-22, see feature 3).

## Animation versions

The original author sent two packages, and they differ:
- `ME2.rar` (Downloads on Alec's PC, unpacked to `C:\Users\Alec\Tools\_xdae-compare\ME2`, not in the repo): Malenia's moveset is in the katana set (`a29.tae`, plus `c0000_a2x.anibnd.dcx` with `a029_*` animations). No behavior file, no `a6x`.
- The package in this repo: Malenia is in her own set `a80` (`a80.tae`, `a080_*` in `c0000_a6x.anibnd.dcx`), plus `c0000.behbnd.dcx`. No `a2x`. In `regulation.bin` the Hand of Malenia has `residentSpEffectId` 5031400, an unchanged game SpEffect. His export `merging-files/EquipParamWeapon.CSV` has -1 there.
- `c0000_a00_hi`, `c0000_a00_lo` and `c0000_a1x` are identical in both. In them, 28 animations are the same in the one-handed (`a000`) and two-handed (`a010`) default sets: the idle `000000`, `020xxx` (walk and run) and `027xxx` (rolls).

What partly fixed it (2026-12-21, tested in game): the three shared animation files (`c0000_a00_hi`, `c0000_a00_lo`, `c0000_a1x`) were removed from the mod, so the game uses its own, and `mod/chr/c0000.anibnd.dcx` was replaced with `extras/c0000.anibnd.dcx`, which only differs in having the unedited `a00.tae` and `a10.tae`. The edited ones are in `merging-files/tae/`. With only the animation files removed, running was too fast (the edited timing data was driving the game's run animations). With both changes, all weapons look and run normally, and the Hand of Malenia keeps Malenia's attacks and Waterfowl Dance. It loses her idle and rolls. Still open: putting those on the Hand only. Its idle and run could go into the `a80` set (which now has only attacks, IDs 30000 and up), with the matching TAE entries; rolls are shared by all weapons and would probably need behavior changes.

Hand-only sets (2026-12-21, tested in game): each weapon takes its idle, walk, run and rolls from a base set chosen by `wepmotionOneHandId`/`wepmotionBothHandId` (0/10 for daggers, katanas and most weapons; 2/12 and 3/13 for greatswords and others, which is why the Blasphemous Blade looked normal with the original files). Weapon sets like `a29` hold only attacks. The Hand of Malenia now has new sets `a04`/`a17` holding the original author's 39 one-handed and 22 two-handed entries (his `a00`/`a10` TAE entries, with imports and HKX sources repointed to the new sets, and his self-contained HKX renamed `a004_*`/`a017_*` in `c0000_a6x`). The game accepts the new set numbers. Result: two-handed idle pose is Malenia's; one-handed idle, running and rolls stay normal, with or without an off-hand item. Those are chosen in `c0000.behbnd.dcx`.

Behavior file (2026-12-21, tested in game): every idle, walk, run and roll selector in the behavior (a CustomManualSelectorGenerator with offset type `IdleCategory`) holds one clip per base set (`a000_…`, `a002_…`, … `a016_…`) and plays the one matching the weapon's set, or `a000` if there is none. The roll selectors (`0271xx`) only had `a000`, so every weapon rolled the same; the vanilla idle selector already had an `a017` clip, which is why the two-handed idle worked first. `tools/anim-sets/behbuild.cs` adds `a004_*`/`a017_*` clips (new internal IDs after the highest) to 102 selectors. The original author had already edited this file the same way for his `a080` attack clips. With this, the Hand has Malenia's idle, walk, run, sprint and rolls in both grips, and other weapons are normal. Reading and writing the behavior needs .NET 10 and Smithbox's Havok libraries (see `tools/anim-sets/README.md`).

## Open question
Tell the original author what his shared animation edits did (see "Animation versions"), in case his own setup is meant to work differently.
