# Movesets: which button plays which animation

Every animation here is one of the enemy's own from the game, converted to the player's skeleton. "Source" is the enemy's animation number (`a000_00xxxx`), "Player slot" the animation it replaces. Two-handed slots start with 32 instead of 30. Anything not listed uses the weapon's normal animation.

Default controls: R1 = light attack, R2 = heavy attack, hold R2 = charged.

## Black Knife (Black Knife Assassin, `c2100`)

Built 2026-12-22. The crouched idle is confirmed in game; everything else is not tested yet. Descriptions come from the animation data (distance, height, timing), not from watching them.

### Movement (sets `a05` one-handed, `a18` two-handed)

| Action | Source | Player slots | What it does |
|---|---|---|---|
| Standing still | `000020` | `000000` | Crouched combat stance |
| Walk forward / back / sideways | `002000` / `002001` / `002002`, `002003` | `0200x0`-`0200x3` | Crouched walk, the assassin's own speed |
| Run | `002100` | `0201x0` | The assassin's own speed, 5.2 m/s (other weapons: 4.0) |
| Sprint | `002100` | `0202x0` | Same animation sped up to the normal sprint speed, 6.0 m/s |
| Dodge forward | `006000` | `0271x0` | Leap, 7.1 m |
| Dodge left / right | `006002`, `006003` | `0271x2`, `0271x3` | Long side leap, 13.8 m |
| Dodge back | `006001` | `0271x1` | Backward slide, 3.1 m |
| Backstep | `006001` | `0270x0` | Same backward slide |

All four weight classes use the same dodges. The invincibility and recovery of the leaps are stretched so control comes back on landing (1.3 s forward, 1.55 s sideways).

### Attacks (set `a81`, one-handed and two-handed play the same animation)

| Action | Source | Player slots | Hits at (s) | What it does |
|---|---|---|---|---|
| R1, 1st | `003002` | `030000` / `032000` | 0.40 | Quick slash, 0.8 m forward |
| R1, 2nd | `003015` | `030010` / `032010` | 0.30 | Slash, 2.5 m forward |
| R1, 3rd | `003016` | `030020` / `032020` | 0.43 | Slash, 1.6 m forward |
| R1, 4th | `003018` | `030030` / `032030` | 0.50 | Slash, 1.6 m forward |
| R1, 5th | `003001` | `030040` / `032040` | 0.57 and 1.27 | Two hits, 2.5 m forward |
| R1, 6th | `003003` | `030050` / `032050` | 0.77 | Lunge, 4.8 m |
| R1 while sprinting | `003003` | `030200` / `032200` | 0.77 | Same lunge |
| R2 while sprinting | `003000` | `030210` / `032210` | 0.77 | Lunge, 3.6 m |
| R1 after a dodge | `003005` | `030300` / `032300` | 0.83 | Spins the dagger in the hand, 3.1 m forward |
| R1 while crouching | `003008` | `030310` / `032310` | 0.23 | Low, very fast attack, 1.7 m forward. **If it hits a human-sized enemy, it starts the grab below.** R1 after a dodge is separate and unchanged. When dual wielding, crouch R1 is still the dodge attack |
| R1 after a backstep | `003008` | `030400` / `032400` | 0.23 | Same lunge as the crouch R1, but no grab. Two-handed it fires the flying red slash |
| The grab (starts when the crouch R1 hits) | `004100` | `031760` | 1.40 | **The assassin's real grab:** leaps in, swings around the enemy, kneels beside them with a hand on their back, raises the dagger, stabs down and rips it out at 2.2 s |
| R2 after blocking a hit (guard counter) | `003014` | `030700` / `032700` | 0.90 and 1.00 | Two quick hits, 4.5 m forward |
| R2, 1st, tapped | `003006` from 0.75 s | `030505` / `032505` | 0.50 | Lunge, one swing |
| R2, 2nd, tapped | `003014` from 0.60 s | `030515` / `032515` | 0.50 and 0.60 | Two quick hits, 3.9 m forward |
| R2 held, 1st or 2nd | `003025` | `030500`, `030510` / `032500`, `032510` (`030501` / `032501` wind-up) | 1.83, 2.03, 2.23 | **The pounce:** crouches, leaps over 2 m up and crashes down 4.8 m ahead with three hits. Hold for about 0.6 s, the game's normal charge time |
| Backstab | `004100` | `031700` | 2.00 | **The grab finisher:** grabs the shoulder with the left hand, swings around the enemy, stabs down as they drop to their knees, rips the dagger out at 3.3 s |
| Riposte (after a parry or stance break) | `004100` | `031710` | 1.43 | Same finisher, faster; the enemy is still standing. Dagger out at 2.1 s |
| Skill (L2) | game's own | - | - | Blade of Death, unchanged animation |

Damage of each attack is the dagger's own for that slot; attacks with extra hits repeat the slot's damage. Wind-ups play 1.5x faster than the enemy's, and recovery after the last hit is capped at 1 s before the next attack.

Not replaced: jump attacks, off-hand and paired attacks, horseback attacks, blocking, and critical hits on large enemies (`031720`-`031760`).

The finisher `004100` is what the assassin plays when its grab connects (ThrowParam `34210000`). The enemy's side of it only exists for players, so here enemies play their normal backstab or riposte reaction, and the move is timed to it. The game pins the enemy to a point in front of the player's position, so that position stays still while the body circles, then catches up once the enemy is let go. The circle is wider than the enemy's own and both arms are bent to reach the shoulder, so the bodies don't overlap (measured against a Godrick soldier, `c3000`). Damage is the game's own, but lands with the later stab.

### The grab (2026-12-22, not tested in game yet)

Matched frame by frame against two videos of the enemy doing it. The assassin's motion, path and timing are her own; only the hands and the crouch are adjusted to reach the enemy.

- It works like the enemy's: an ordinary hit starts it, no backstab needed, from any side. The hit has a throw ID of its own (AtkParam `115148` / `115348`, `throwTypeId` 41), used only by the Black Knife's animation set.
- ThrowParam rows `10cccc41` (cccc = enemy ID) cover the 70 enemy types that have the game's "stabbed while lying on the ground" reaction (`11050`), such as soldiers and knights. Everything else, including players, most bosses and other assassins, just takes the hit.
- The grab is on crouch R1 only. It was first on R1 after a backstep, which went back to its normal hit and red slash.
- The first version (0041) did not grab in game: two-handed, only the red slash was seen. Since 0042 the hit is built from the game's own player grab (Lifesteal Fist, AtkParam `300000025`): light knockback, two body-sized hit spheres next to the blade, a 6 m throw range, and no red slash on this attack. Not confirmed in game yet.
- Crouch R1: the game gives daggers no crouch attack of their own; its script swaps in the attack after a dodge. `mod/action/script/c0000.hks` is the game's own script with that one check changed (`IsUseStealthAttack`), so moveset 81, used only by the Black Knife, uses the separate crouch slot. After a game update, make this file again from the new game script with `tools/anim-sets/crouchpatch.py`.
- Difference from the real one: the victim in the videos is bent over on hands and knees. Only players have that reaction, so enemies are thrown flat on the ground instead, and she crouches lower.
- Damage is the game's own for stabbing a downed enemy (behavior `530`), on top of the first hit.
- The slot `031760` is also the game's critical on one enemy (`c4460`), so a critical on that one with the Black Knife shows this animation.

### Red effects, debuff and reach (2026-12-22, not tested in game yet)

All from the game's own files. The exact times are in `tools/anim-sets/blackknife-effects.txt`.

| What | Where | Source |
|---|---|---|
| Red glow on the dagger, red swing and hit | Every attack in the table above, finishers included. Not on jump attacks, which use the shared dagger animations | Blade of Death's effects `450274`, `450273`, `450270` |
| Flying red slash | Two-handed only: 4th R1, R2 while sprinting, R1 after a backstep, held R2 (both), 2nd tapped R2, guard counter (two slashes) | Blade of Death's projectile (behavior `3900`, Bullet `2580`), free of FP cost |
| Assassin's effect on the dagger | 1st tapped R2 | `621000` from `003006` |
| Assassin's effect at the feet | 2nd tapped R2, guard counter, left and right dodges | `621000` from `003014`, `006002`, `006003` |
| Assassin's leap effects: dagger, blade trail, landing | Held R2 | `621030`, `621020`, `621031` from `003025` |
| Assassin's blood effects at the stab and when the dagger comes out | The grab | `220701`, `220706`, `220711` from `004100` |
| Destined Death on every hit | Any hit with the Black Knife | SpEffects `6850` (drains health for 2 s), `6860` (max HP -10% for 15 s), `6865` (max HP -10% for 45 s), in the weapon's `spEffectBehaviorId0`-`2` |
| Long reach | Every attack | The tip of the hitbox (dummy 100 in `mod/parts/wp_a_0101*.partsbnd.dcx`) is moved from 0.48 m to 3.23 m from the grip. The dagger looks the same size |

## Hand of Malenia (Malenia, `c2120`)

Made by the original author; the sources were found by comparing his files with the game's.

### Movement (sets `a04` one-handed, `a17` two-handed)

| Action | Source | Player slots |
|---|---|---|
| Standing still | `000020` | `000000` |
| Walk forward / back | `002001` (played backwards for forward) | `0200x0`, `0200x1` |
| Walk sideways | `002002`, `002003` | `0200x2`, `0200x3` |
| Run and sprint | `002100` | `0201x0`, `0202x0` |
| Dodge forward | `006000` | `0271x0` |
| Dodge sideways | `006002`, `006003` (medium weight: `003025`, `003026`) | `0271x2`, `0271x3` |
| Dodge back | `006011` (medium weight: `003027`) | `0271x1` |
| Backstep | `006011` | `0270x0` |

### Attacks (set `a80`)

| Action | One-handed source (slot) | Two-handed source (slot) |
|---|---|---|
| R1, 1st | `003000` (`030000`) | `003035` (`032000`) |
| R1, 2nd | `003001` (`030010`) | `003009` (`032010`) |
| R1, 3rd | `003002` (`030020`) | `003011` (`032020`) |
| R1, 4th | `003003` (`030030`) | `003012` (`032030`) |
| R1, 5th | `003004` (`030040`) | `003036` (`032040`) |
| R1 while sprinting | `003010` (`030200`) | `003016`, approximate match (`032200`) |
| R2 while sprinting | `003019`, approximate match (`030210`) | `a002_003006` (`032210`) |
| R1 after a dodge | `003013`, travels further than the original (`030300`) | `003007` (`032300`) |
| R1 after a backstep | `003030` (`030400`) | `003017`, approximate match (`032400`) |
| R2 after blocking a hit (guard counter) | `003022` (`030700`) | same as one-handed |
| Skill (L2) | Waterfowl Dance, the game's own | |
