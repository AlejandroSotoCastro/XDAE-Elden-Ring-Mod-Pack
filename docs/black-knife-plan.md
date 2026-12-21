# Black Knife Assassin playstyle: plan

## Goal
Play as a Black Knife Assassin. Every ability is tied to the **Black Knife dagger** and works only while it is equipped. No other weapon changes, so other players keep their own builds (same approach as the Malenia playstyle on the Hand of Malenia).

## Where the work goes
Everything is added to the existing files in `mod/` (see README): `regulation.bin` for params, the `chr/c0000*` files for animations and behavior, and `msg/engus/` for text. No separate mod.

## Features, in build order
1. **Invisibility:** a SpEffect that stays on while the dagger is equipped (the weapon's resident SpEffect in EquipParamWeapon). Use Unseen Form or Assassin's Approach as the reference.
   - *Built 2026-12-21 but not in the committed file yet. See "Current status".* New SpEffect `1010100` "[XDAE] Black Knife - Unseen (resident)" is a copy of Unseen Form (`1467000`): see-through look (vfx `1467000`, stateInfo 8) and enemies spot you at 40% of the normal sight range. It also has silent footsteps from Assassin's Approach (`hearingSearchEnemyRate` 0). Its duration is -1 and the life-extend flags are off, so it lasts exactly as long as the dagger is equipped. The Black Knife (EquipParamWeapon `1010000`) has `residentSpEffectId` = `1010100`. Fall damage is unchanged.
2. **Blade of Death:** the dagger's existing skill. Tune damage, the max-HP reduction and the FP cost.
3. **Assassin dodges:** move the Black Knife Assassin enemy's dodge and teleport animations onto the player, the same way the Malenia animations were (see `merging-files/` and `mod/chr/_DSAS_PROJECT.json`), and gate them to the dagger. This is the hardest part.

## First steps on the gaming PC
1. Back up the game's original `regulation.bin`.
2. Install Mod Engine 2, Seamless Coop, Smithbox and DS Anim Studio.
3. Follow the README setup, including changing the `E:\` game paths in `mod/project.json` and `mod/chr/_DSAS_PROJECT.json` to your install.
4. Launch once and check that the Malenia playstyle works before changing anything.
5. Start with feature 1.

## Current status (2026-12-21, paused)

**Nothing from this plan is in the committed `mod/regulation.bin` yet.** It's still the friend's original file.

What happened:
1. Feature 1 and the Kalé shop rows (`100508` Black Knife, `100509` Hand of Malenia, 1 rune each) were added through Smithbox and saved, but didn't appear in game.
2. Cause: the mod's `regulation.bin` is version 1.17.1 (`11711000`) and the game is 1.17.3 (`11730034`). The game keeps a copy of its params in each save and uses whichever is newer, so it ignores the mod's params. **This also means the friend's Malenia param changes have never been active on game 1.17.3.**
3. Smithbox's Param Upgrader (Param Editor → View → Tool Window → "Data: Param Upgrader") upgraded the params to 1.17.3 with 0 conflicts and kept all our changes. But loading a save then failed with "game data is corrupted" at the title screen.
4. Repacking the same params with the game's own compression settings made the game crash at startup, so that's not the fix either. The committed file was restored, and the game works again (with mod params ignored).

What we know about the upgraded file:
- Its data is clean. Compared with vanilla 1.17.3, only 5 params differ: EquipParamProtector (770000–771100, Malenia armor), EquipParamWeapon (1010000, 9020000), SwordArtsParam (1028), plus our added rows in SpEffectParam (1010100) and ShopLineupParam (100508, 100509). Every param has the vanilla row size.
- It is 2.54 MB against the game's 2.05 MB, because Smithbox writes row names into every param (+2.66 MB uncompressed) and compresses less (ZSTD level 15 against 21).

Best guess, not confirmed: the save's copy of the params has a size limit, and the named file is too big for it. Next step: in Smithbox's Param Editor, **Tools → Row Names**, see whether it can strip the names before saving. Then save, check that the file is no bigger than the game's, and test that a save loads. Only commit once a save loads.

Backups (outside the repo, on Alec's PC): `C:\Users\Alec\Tools\_xdae-backups\regulation-1.17.3-smithbox-upgraded-with-blackknife.bin` is Smithbox's upgraded file with all changes. `smithbox-mcp-client.py` in the same folder is the script Claude used to drive Smithbox's MCP server (Smithbox → turn on its MCP server; it listens on 127.0.0.1:22730).

## Open question
`extras/c0000.anibnd.dcx` differs from `mod/chr/c0000.anibnd.dcx`. Ask the original author whether it's needed.
