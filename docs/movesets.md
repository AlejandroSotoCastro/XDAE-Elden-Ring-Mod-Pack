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
| R1 after a backstep | `003008` | `030400` / `032400` | 0.23 | Low, very fast attack, 1.7 m forward. On the enemy this is a grab; here it is a normal hit |
| R2 after blocking a hit (guard counter) | `003014` | `030700` / `032700` | 0.90 and 1.00 | Two quick hits, 4.5 m forward |
| R2, 1st, tapped | `003006` from 0.75 s | `030505` / `032505` | 0.50 | Lunge, one swing |
| R2, 2nd, tapped | `003014` from 0.60 s | `030515` / `032515` | 0.50 and 0.60 | Two quick hits, 3.9 m forward |
| R2 held, 1st or 2nd | `003025` | `030500`, `030510` / `032500`, `032510` (`030501` / `032501` wind-up) | 1.83, 2.03, 2.23 | **The pounce:** crouches, leaps over 2 m up and crashes down 4.8 m ahead with three hits. Hold for about 0.6 s, the game's normal charge time |
| Backstab | `004100` from 0.57 s | `031700` | 0.83 | **The grab finisher:** raises the dagger, stabs down, holds, rips it out at 3.33 s |
| Riposte (after a parry or stance break) | `004100` from 0.80 s | `031710` | 0.50 | Same finisher, faster; rips the dagger out at 2.10 s |
| Skill (L2) | game's own | - | - | Blade of Death, unchanged animation |

Damage of each attack is the dagger's own for that slot; attacks with extra hits repeat the slot's damage. Wind-ups play 1.5x faster than the enemy's, and recovery after the last hit is capped at 1 s before the next attack.

Not replaced: jump attacks, off-hand and paired attacks, horseback attacks, blocking, and critical hits on large enemies (`031720`-`031760`).

The finisher `004100` is what the assassin plays when its grab connects (ThrowParam `34210000`). The enemy's side of it only exists for players, so here enemies play their normal backstab or riposte reaction, and the stab and pull-out are timed to match it. Its opening spin is left out, because it would swing the enemy around. Damage and critical-hit rules are the game's own.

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
