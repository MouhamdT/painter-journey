# Spec: Health and restart

## Goal

The player has 3 HP, sees them as 3 pips on screen, sees a clear orange-red flash when hit, and restarts the room after a short pause at 0 HP. This is the "lose" rule from Docs/HLD.md ("Health reaches zero, and the player restarts the current room"). With only 3 HP every hit matters, which gives the tension, and a quick, clean restart keeps it fair. It also adds the shared `Health` component that the enemies use later.

## Decisions

| Config field (PlayerConfig) | Value | What it does |
|---|---|---|
| `maxHealth` | 3 | The player's HP at the start of the room |
| `hitFlashDuration` | 0.15 | Seconds the player stays orange-red after a hit that doesn't kill it |
| `restartDelay` | 1.0 | Seconds between reaching 0 HP and Room01 reloading |

| Element | Decision |
|---|---|
| A hit | Costs 1 HP. Enemies later call `TakeDamage(1)`. Nobody is protected after a hit, except the boss (`Protect`, boss spec) |
| Testing damage | Two test-only items in the ⋮ menu of the Health component: "Take 1 damage" and "Heal 1". No hazards or debug keys |
| Invulnerability after a hit | None (rejected in Session 1). Every hit counts, even during the flash |
| Knockback | None in this spec |
| HP display | 3 paint drops as pips in the top-left corner (tiles-and-ui spec), 48 × 48 px, 15 px apart, 54 px from the top and left edges (at the 1920 × 1080 reference resolution). Full pip: a sky blue drop (`hp-full`). Empty pip: an empty grey outline (`hp-empty`). The pips go from left to right, and the right-most full pip empties first |
| Hit feedback | The whole shape of the player turns orange-red (#E0603A) for 0.15 s, then back to its normal picture (characters spec). It can still move and be hit |
| Death (HP reaches 0) | No flash. The player loses its colour (the picture `painter-grey`), stops in place (also in mid-air, no falling) and ignores all input. After 1.0 s Room01 reloads |
| After the reload | The player is back at x = −6, y = −3.25, facing right, 3 HP, 3 full pips, normal colours |
| Falling below y = −10 | Back to the start with `fallDamage` (1) HP less, and no reload unless that kills the player (changed by the room-02 spec) |

## Acceptance criteria

How to test damage: in Play Mode select Player, click the ⋮ menu on its Health component and choose "Take 1 damage" or "Heal 1". The Health component shows the current HP in the Inspector.

1. When I open Room01 and press Play, three full blue drops are in the top-left corner and the Health component shows current HP 3.
2. With the player at 3 HP, when I choose "Take 1 damage", the right-most drop becomes an empty outline, HP shows 2 and the player turns orange-red for about 0.15 s, then back to its normal picture.
3. With the player at 2 HP, when I choose "Take 1 damage", the middle drop becomes empty too, HP shows 1 and the player flashes orange-red again.
4. With the player at 1 HP, when I choose "Take 1 damage", all three drops are empty, HP shows 0 and the player loses its colour (no flash) and stops where it is.
5. During the 1.0 s after death, when I hold A, D, W or Space, the player doesn't move, jump, attack or flip.
6. After the player dies, when I wait, Room01 reloads about 1.0 s later: the player stands at x = −6, y = −3.25 facing right in its normal colours, with three full pips and HP 3.
7. While the player is in the air during a full jump at 1 HP, when I choose "Take 1 damage", the player freezes in mid-air (it doesn't fall) and Room01 reloads about 1.0 s later.
8. With the player at 1 HP, when I choose "Heal 1", HP shows 2, the middle drop turns blue again and the player doesn't flash.
9. With the player at 3 HP, when I choose "Heal 1", nothing changes: HP stays 3, the pips stay full and nothing flashes.
10. While I hold D and the player runs right at 3 HP, when I choose "Take 1 damage", the player flashes orange-red and keeps running at Linear Velocity x = 7, with no knockback and no slowdown.
11. With the player at 3 HP, when I choose "Take 1 damage" twice within 0.15 s, HP drops to 1 (both hits count) and the player stays orange-red until about 0.15 s after the second hit.
12. During the 1.0 s after death, when I choose "Take 1 damage" or "Heal 1", nothing changes: HP stays 0 and Room01 still reloads once, about 1.0 s after the death.
13. With the player at 2 HP, when I set Transform > Position Y to −12 in the Inspector, the player is back at x = −6 on the floor, HP shows 1 with two empty drops, and Room01 does not reload.
14. With Play Mode stopped, when I set `maxHealth` to 5 on `Assets/_Game/Config/PlayerConfig.asset` and press Play, five full pips appear and HP shows 5. After the test I set it back to 3.
15. With Play Mode stopped, when I set `restartDelay` to 3 and press Play, then take the player to 0 HP, Room01 reloads about 3 s after the death. After the test I set it back to 1.0.
16. When I select Player and look at its components, and at the HUD and restart objects, none of them has a number field for HP, flash time or restart delay. Those numbers only appear on PlayerConfig.
17. During all the checks above, the Console shows no errors or warnings, and all 23 checks in Docs/Specs/player-movement.md still pass.

## Edge cases

- **Damage bigger than the HP left:** HP stops at 0, never goes below 0, and the player dies.
- **Heal above the maximum:** HP stops at the maximum (3). Nothing changes and nothing is announced when HP was already full.
- **Damage or heal of 0 or less:** ignored, with no change and no event.
- **Anything after death:** further damage and heals are ignored, the death is announced only once and the reload happens only once.
- **A hit during the flash:** it counts. The flash timer restarts from that hit, so the player stays orange-red 0.15 s after the last hit.
- **The killing hit:** no flash. The player loses its colour at once.
- **Death in mid-air:** the player freezes where it is, with no falling, then the room reloads.
- **Keys held during the death pause:** ignored. When the room reloads the player starts standing still, even if a key is still held, until the movement code reads the key again on the next frames.
- **Below y = −10:** back to the start with 1 HP less. At 1 HP it's a death, and the room reloads as usual.
- **Esc during the death pause:** nothing (Pause is only a binding in HA02).

## Examples

- Before: 3 HP, three full pips. I do: "Take 1 damage". After: 2 HP, pips full-full-empty, the player is orange-red for 0.15 s.
- Before: 1 HP, running right. I do: "Take 1 damage". After: 0 HP, all pips empty, the player is dark and frozen. 1.0 s later the room reloads with the player at x = −6 and three full pips.
- Before: 1 HP. I do: "Heal 1" three times. After: 3 HP, three full pips. The third heal changes nothing.
- Before: 2 HP. I do: drop the player below y = −10. After: back at x = −6 with 1 HP.

## Out of scope

- Enemies and enemy damage, including how often an enemy can hurt you while touching you (enemy-type-a and enemy-type-b specs).
- Knockback when hit.
- Invulnerability or a cooldown after a hit (rejected in Session 1).
- Hazards and spikes. Gaps and fall damage came later, in the room-02 spec.
- Health pickups or any way to heal in gameplay. "Heal 1" is only a test button.
- A "You died" screen, a game over screen or lives.
- Sound for hits and death (HA04).
- Enemy health bars.
- Restart animations, fades or screen shake.
- Any pause menu.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/Specs/player-movement.md` and the code from the player movement build (`Assets/_Game/Scripts/Player/`, `Assets/_Game/Config/PlayerConfig.asset`, `Assets/_Game/Scenes/Room01.unity`). This spec builds on it, so match its names.

What to create or change:
- `Assets/_Game/Scripts/Core/Health.cs` (namespace `PainterJourney.Core`): the only place HP changes. It has `TakeDamage(int)` and `Heal(int)`, a `Changed` event (current and maximum HP) and a `Died` event that fires once. It shows the current HP in the Inspector, and has `[ContextMenu]` items "Take 1 damage" and "Heal 1". It gets its maximum from its owner's config (for the player, `PlayerConfig.maxHealth`) rather than a number field of its own, so the enemies can reuse it with their own configs.
- `PlayerConfig`: add `maxHealth`, `hitFlashDuration` and `restartDelay` with the values above.
- The player: listens to its Health for the flash and the death (grey picture, freeze, ignore input). `CharacterArt` on the child `Art` shows both.
- `Assets/_Game/Scripts/UI/` (namespace `PainterJourney.UI`): a HUD script that creates one pip per maximum HP and listens to `Health.Changed`. Use a uGUI Canvas (Screen Space Overlay, Canvas Scaler scaling with screen size, reference 1920 × 1080) in Room01. The game code never references the UI: the HUD gets the Health reference from the Inspector.
- `Assets/_Game/Scripts/Rooms/` (namespace `PainterJourney.Rooms`): a small component in Room01 that listens to the player's `Health.Died`, waits `restartDelay` and reloads the active scene, so later rooms can reuse it. It gets the Health reference from the Inspector.

Rules from CLAUDE.md that matter here:
- No `Find*` calls and no singletons: every reference comes from the Inspector.
- Scene and asset changes go only through the Unity CLI.
- Never edit .unity, .prefab or .asset files as text.
- Never commit.
- Make sure the HUD shows the right pips on the very first frame, whatever order `Awake`/`OnEnable`/`Start` run in.
