# Spec: the boss, the Grey

## Goal

The Grey is the last fight. It is a tall figure under an old dust sheet, with one eye in the dark hood and a huge worn brush. It took the color out of the world. It waits in the great hall, where the painting hangs between the curtains, all in grey. Every hit brings a part of the color back, so the painting shows how the fight is going. The boss has three attacks. Each one starts with its own warning and can be dodged with the moves the player already has. Beating it paints the last part, and the Ending shows the finished painting (the win condition in Docs/HLD.md).

## Decisions

| Config field (BossConfig, new) | Value | What it does |
|---|---|---|
| `maxHealth` | 12 | The boss's HP. Each brush hit takes 1 |
| `hitProtection` | 0.6 | Seconds it blinks after a hit. While it blinks, it can't be hurt again |
| `blinkTime` | 0.2 | Seconds of cream, then seconds of normal, while it blinks (characters spec) |
| `firstAttackDelay` | 1.5 | Seconds from the room starting to the first warning |
| `restTime` | 1.2 | Seconds it rests after each attack |
| `restTimeAngry` | 0.8 | The same from half HP (6) down |
| `contactDamage` | 1 | Damage of the dash and of the slam |
| `dashWarning` | 0.6 | Seconds it leans back before the dash |
| `dashSpeed` | 14 | Units per second |
| `dashPast` | 3 | It stops when it is this far past the player, or at the wall |
| `shotWarning` | 0.5 | Seconds its eye is orange-red before the first shot |
| `shotCount` | 3 | Shots in a row |
| `shotInterval` | 0.4 | Seconds between them |
| `blobSpeed` | 8 | Speed of a shot |
| `blobSize` | 0.5 | Width and height of a shot and of a splash |
| `blobDamage` | 1 | Damage of a shot and of a splash |
| `slamWarning` | 0.5 | Seconds it crouches before the jump |
| `slamTime` | 0.9 | Seconds from the take-off to the landing |
| `slamHeight` | 5 | How many units its feet rise |
| `splashSpeed` | 7 | Speed of the two splashes along the floor |

| Element | Decision |
|---|---|
| Scene | `Assets/_Game/Scenes/BossRoom.unity`, a copy of Room04 without the darkness, the ledges and the enemies. Same size, same fixed camera |
| Room | Only a flat floor, top at y = −4, so there is no safe place. The door is on the floor in the right wall, as in Room 4 |
| Start | The player at x = −9 with 3 HP. The boss on the floor at x = 5 |
| Look of the boss | The picture `grey`, a dust sheet in dark and mid grey, with a hit box of 1.6 × 2.4. One round eye in the hood shows the attack, and while it rests the hood is empty |
| Brush | A big worn brush behind the body that shows the attack: on its back while it rests, behind it for the dash, overhead for the slam, straight up for the shots. It never hurts the player |
| Order of attacks | Dash, slam, shots, then from the start again. Always the same, so the player can learn it. The dash never follows the slam, because a player who jumps over the splash would land too late to jump over the dash |
| Dash | It leans back for 0.6 s with a yellow eye (#F2D27A). Then it dashes along the floor toward the side where the player is at that moment. It doesn't turn during the dash. If it stands at a wall and there is no room to dash on the player's side, it turns around and dashes into the room |
| Slam | It crouches for 0.5 s with a cream eye (#F0DFB8). Then it jumps, and lands where the player was at the take-off. The landing sends one splash along the floor to each side. A slam that hits the player makes no splash |
| Shots | Its eye turns orange-red (#E0603A) for 0.5 s. Then it fires 3 shots from the bristles of its brush, above its head, each one at the place where the player is at that moment. They are normal paint blobs, so the brush washes them away. When a shot hits the player, the boss stops shooting |
| What hurts | Only the dash, the falling half of the slam, the shots and the splashes. One dash or slam costs 1 HP at most, and so do the shots at close range. Touching the boss at any other time is harmless |
| Rest | After each attack it stands still with an empty hood. This is the best time to hit it, but a hit counts at any time when it isn't blinking |
| Angry | From 6 HP down the rests are shorter. The warnings never change |
| HP of the boss | No bar. The color of the painting shows it |
| The color comes back | The whole painting hangs on the back wall in grey. Each hit brings back 1/12 of its color. At 0 HP it is in full color. The hall and the frame stay grey (backgrounds spec) |
| The boss dies | It disappears, its shots disappear with it, and the door opens after 0.5 s, as in the other rooms |
| The player dies | BossRoom restarts after 1 s, with 3 HP, 12 HP for the boss and a grey painting |
| Order of screens | ... → Room04 → painting (part 4) → BossRoom → painting (part 5) → Ending |
| Painting, part 5 | Sky and grass as in the other parts, and the painter with a red beret at an easel |
| Ending | All 5 parts in color, "5 of 5 parts painted", and the title "The painting is finished" instead of "The journey continues..." |

How the player can avoid each attack, worked out from the config values and measured again in Play Mode:

| Attack | Way out | Time for it |
|---|---|---|
| Dash | Jump over it. The player's feet are above the boss for 0.55 s | About 0.4 s to press jump when standing still, about 0.2 s when running away |
| Shots | Wash them away. Right next to the boss, step back first | The warning of 0.5 s is enough to walk 3 units back |
| Slam | Walk away | Up to 0.5 s after the take-off |
| Splash | Jump over it, or wash it away | It passes in 0.2 s, and a jump lasts 1 s |

## Acceptance criteria

To start here quickly, open `Assets/_Game/Scenes/BossRoom.unity` and press Play.

1. When I open BossRoom and press Play, I see the player on the left, the Grey under its dust sheet at x = 5, the grey painting on the back wall of the hall, a closed door at the bottom right and 3 HP pips.
2. When I wait 1.5 s, the boss leans back with a yellow eye for 0.6 s and then dashes toward me at 14 units per second.
3. With the player standing still, when I jump just before the boss arrives, it passes under me, and I keep 3 HP. When I don't jump, I lose exactly 1 HP.
4. When the dash is over, the boss stands 3 units behind me, or at the wall, and rests for 1.2 s with an empty hood.
5. When the boss attacks the second time, it crouches for 0.5 s with a cream eye, jumps and lands 0.9 s later where I stood at its take-off. When I walk away, I lose no HP from the landing.
6. When the boss lands without hitting me, two splashes run along the floor, one to each side. When I jump over mine, I lose no HP.
7. When the boss attacks the third time, its eye is orange-red for 0.5 s, and then 3 shots fly at me, 0.4 s apart. When I swing at one, it disappears, and I lose no HP.
8. When the slam hits me, I lose exactly 1 HP, and no splash appears.
9. When I touch the boss while it rests or warns, I lose no HP.
10. When I hit the boss, it blinks cream 2 times in 0.6 s and loses 1 HP. When I hit it again while it blinks, it loses nothing.
11. After each hit, the painting has a little more color: nothing at 12 HP, half at 6 HP, everything at 0 HP.
12. When the boss has 6 HP or less, it rests for 0.8 s instead of 1.2 s. Its warnings take as long as before.
13. When the boss dies, it and its shots disappear, and the door opens 0.5 s later.
14. When I die, BossRoom restarts after about 1 s with everything as at the start.
15. When I finish Room04 and press Space after the wipe, BossRoom loads.
16. When I finish BossRoom, the painting shows parts 1 to 4 in color, wipes part 5 in 1.5 s and says "Part 5 of 5". Part 5 shows the painter at an easel.
17. When I press Space after that wipe, the Ending shows the title "The painting is finished", all 5 parts in color and "5 of 5 parts painted".
18. With Play Mode stopped, when I set `maxHealth` to 2 on `BossConfig.asset` and press Play in BossRoom, two hits beat the boss. After the test I set it back to 12.
19. When I play Rooms 1 to 4, they look and behave as before.
20. During all the checks above, the Console shows no errors or warnings.

## Edge cases

- **The player stands at a wall during the dash:** a jump still works. The dash ends at the wall, and the boss is harmless from then on, also when the player lands on it.
- **The player stands in the corner behind the boss:** the corner isn't safe. The boss turns around during the warning and dashes from there, so the player has to jump.
- **The player only hits and never dodges:** the player loses. The fight can't be won by attacking alone.
- **The player jumps over the boss during the warning of the dash:** the boss turns with the player. The direction is fixed only when the dash starts.
- **The player runs away from the dash:** it doesn't help, because the boss stops only when it is 3 units past the player. The player has to jump.
- **The player stands inside the boss when it jumps:** the rise is harmless. There is still time to walk away.
- **The player stands close to a wall:** the slam lands as close to the wall as the boss fits.
- **The boss gets its 6th hit during an attack:** the attack goes on as normal. The next rest is the first short one.
- **One swing touches the boss and a shot:** both are hit.
- **The boss and the player die at the same moment:** the player is dead, so the room restarts.
- **A shot is in the air when the boss dies:** it disappears, so the player can't die after winning.
- **Keys held when the room loads:** Space doesn't swing the brush, and W doesn't jump, until it is pressed again.

## Examples

- Before: 3 HP, the boss leans back 8 units away. I do: wait, then press W when it starts. After: it passes under me and rests 3 units behind me. I turn and hit it twice.
- Before: the boss has 7 HP, and the painting is almost half in color. I do: hit it once. After: the painting is half in color, and the boss rests less from now on.
- Before: the boss has 1 HP. I do: hit it. After: the whole painting is in color, the boss is gone, and the door opens.

## Out of scope

- More attacks, random attacks or a second boss.
- A health bar for the boss, a cutscene, text or dialogue.
- Protection for the player after a hit. The other rooms don't have it either.
- Sounds, music, particles and camera shake (HA04).

## Context for the agent

Read first: `CLAUDE.md`, `Docs/Plans/boss.md`, and the specs `brush-attack`, `enemy-type-a`, `enemy-type-b`, `room-04`, `painting-reveal` and `ending`.

This spec replaces some older lines. Update them in the same task as the code, including their criteria, edge cases and examples:
- `room-04`, `painting-reveal` and `ending`: BossRoom follows Room04, and the full game ends with "5 of 5" and the new title.
- `main-menu`, `painting-reveal` and `room-clear-door`: the build list.
- `health-and-restart`: HP can be protected for a moment.
