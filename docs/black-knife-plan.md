# Black Knife Assassin playstyle: plan

## Goal
Play as a Black Knife Assassin. Every ability is tied to the **Black Knife dagger** and works only while it is equipped. No other weapon changes, so other players keep their own builds (same approach as the Malenia playstyle on the Hand of Malenia).

## Where the work goes
Everything is added to the existing files in `mod/` (see README): `regulation.bin` for params, the `chr/c0000*` files for animations and behavior, and `msg/engus/` for text. No separate mod.

## Features, in build order
1. **Invisibility:** a SpEffect that stays on while the dagger is equipped (the weapon's resident SpEffect in EquipParamWeapon). Use Unseen Form or Assassin's Approach as the reference.
2. **Blade of Death:** the dagger's existing skill. Tune damage, the max-HP reduction and the FP cost.
3. **Assassin dodges:** move the Black Knife Assassin enemy's dodge and teleport animations onto the player, the same way the Malenia animations were (see `merging-files/` and `mod/chr/_DSAS_PROJECT.json`), and gate them to the dagger. This is the hardest part.

## First steps on the gaming PC
1. Back up the game's original `regulation.bin`.
2. Install Mod Engine 2, Seamless Coop, Smithbox and DS Anim Studio.
3. Follow the README setup, including changing the `E:\` game paths in `mod/project.json` and `mod/chr/_DSAS_PROJECT.json` to your install.
4. Launch once and check that the Malenia playstyle works before changing anything.
5. Start with feature 1.

## Open question
`extras/c0000.anibnd.dcx` differs from `mod/chr/c0000.anibnd.dcx`. Ask the original author whether it's needed.
