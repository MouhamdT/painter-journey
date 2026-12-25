# Spec: Characters with real art

## Goal

The four characters get their real pictures instead of the squares: the painter, the grey duck (Chaser), the paint pot (Shooter) and the Grey (Boss). The world is grey and dangerous, and the painter is the only colourful thing in it (Docs/HLD.md, Docs/ArtStyle.md). The player sees at once who is who, who was hit and what comes next. The fights stay exactly as hard as they are: every hit box, speed and time stays the same.

## Decisions

New numbers. They only change how things look:

| Config | Field | Value | Meaning |
|---|---|---|---|
| `PlayerConfig` | `bobPixels` | 2 | How many art pixels the painter's picture goes up with each step |
| `PlayerConfig` | `bobsPerSecond` | 5 | Steps per second while running |
| `ChaserConfig` | `bobPixels` | 2 | The same for the duck |
| `ChaserConfig` | `bobsPerSecond` | 4 | The same for the duck |
| `ShooterConfig` | `shakeTime` | 0.4 | Seconds the pot shakes before each shot |
| `ShooterConfig` | `shakePixels` | 1 | How many art pixels it moves to each side |
| `ShooterConfig` | `shakesPerSecond` | 10 | How often it goes left and right per second |
| `BossConfig` | `blinkTime` | 0.12 | Seconds of cream, then seconds of normal, while the Grey is protected. 5 × 0.12 = 0.6, so it starts and ends with cream |

`hitFlashDuration` (0.15 s) and `hitProtection` (0.6 s) keep their values.

| Element | Decision |
|---|---|
| Pictures | `painter`, `duck`, `paint-pot` and `grey` from `Assets/_Game/Art/Sprites/`, in their own colours, at 32 pixels per unit |
| Hit boxes | Not changed: painter 1 × 1.5, duck and pot 1 × 1, the Grey 1.6 × 2.4. Only the picture turns, bobs and shakes. The hit box and the painter's light never do |
| Painter turns | With its facing. The small dark facing marker goes away |
| Duck turns | Toward where it walks or jumps. Standing still, it keeps its side. It starts facing left, toward the painter |
| Pot turns | Toward the painter, all the time |
| Walking | The picture goes up by whole pixels and back down, never below the floor. The painter bobs only when it runs on the ground, the duck only when it walks on the floor |
| Shot warning | The pot shakes for the last 0.4 s before every shot, also before the first one. The shots come at the same times as before |
| Hit flash | The whole shape in one colour for 0.15 s: cream (#F0DFB8) for the duck and the pot, orange-red (#E0603A) for the painter |
| The Grey after a hit | It blinks for the 0.6 s in which it can't be hurt: cream, normal, cream, normal, cream, 0.12 s each. When the last cream ends, a hit counts again |
| The painter at 0 HP | The colour goes away: a grey version of the picture (`painter-grey`), for the 1 s until the room restarts. In the dark Room 4 it's visible until its light has closed after 0.5 s, as before |
| Brush stroke | A sky blue pixel stroke (`brush-stroke`), as big as the hit box, mirrored to the side of the swing |
| Paint blobs | Round orange-red blobs: `blob` for the pot, `blob-boss` for the Grey's shots and splashes. Their hit boxes stay 0.4 and 0.5 |
| Size of stroke and blobs | Code scales these pictures to their hit boxes, at most 2 % with today's numbers. This is the only exception to the rule that a sprite is never scaled |
| Room 4 | The glowing eyes have exactly the shape and place of the eyes in the pictures, and they turn, bob and shake with them |
| The Grey's eye | A round eye in the dark hood: yellow (#F2D27A) for the dash, cream (#F0DFB8) for the slam, orange-red (#E0603A) for the shots. While it rests, the hood is empty |
| The Grey's brush | A big worn brush (`grey-brush`) that only shows the attack. It never hurts the player. The poses are in the next table |

| The Grey | Its brush |
|---|---|
| Rests | On its back, bristles up behind the shoulder |
| Dash, warning and attack | Behind it, on the side away from where it dashes |
| Slam, warning and jump | Overhead |
| Shots, warning and attack | Straight up, so the shots come out of the bristles. When the last shot leaves, the rest starts and the brush goes back on its back |

The brush is always drawn behind the body, so it never covers the hood.

## Acceptance criteria

To look at one moment for longer, press Pause in the Editor and then Step.

1. When I press Play in any of the five rooms, I see the painter, ducks, pots and the Grey as pictures. No purple, teal or light grey square and no facing marker is left. In the dark Room 4 I see the painter, the glowing eyes and what is inside the light.
2. With the painter standing still, when I tap A and then D, the picture turns left and then right on the same frame.
3. While I hold D on the ground, the picture goes up 2 pixels and down again 5 times per second. When I release D, it stands still on the floor. In the air and against a wall it doesn't bob.
4. When I run past a duck that has noticed me, it turns around when it starts to walk back.
5. When I run from one side of a pot to the other, it turns toward me as I pass it.
6. With a pot in view, when I wait for a shot, it shakes for 0.4 s and then the blob leaves it. In Room01 the first blob still comes 2.0 s after the start, and the next ones every 2.0 s.
7. When I hit a duck or a pot and it survives, its whole shape is cream for 0.15 s.
8. When the painter is hit and survives, its whole shape is orange-red for 0.15 s.
9. In Room01, when the painter reaches 0 HP, it turns grey and stays visible for 1 s. After the restart it has its colours back.
10. When I press J, a sky blue stroke appears for 0.1 s on the side I face. It is 1.5 wide and 1.2 tall, as before.
11. When a pot shoots, a round orange-red blob flies at me. When my stroke touches it, it disappears, and I lose no HP.
12. When I press Play in Room04, I see two yellow eyes and two orange-red eyes in the dark. When I walk up to the duck, the glowing eyes lie exactly on the eyes of the picture, whichever side it faces.
13. When I open BossRoom and wait, the Grey rests with an empty hood and the brush on its back. After 1.5 s it leans back with a yellow eye and the brush behind it.
14. Before the slam the eye is cream and the brush is overhead. Before the shots the eye is orange-red, the brush points up, and each of the 3 shots starts where the bristles are during the attack.
15. With 3 HP, when I jump over the dash and only the brush behind the Grey passes through me, I still have 3 HP.
16. When I hit the Grey, it blinks cream 3 times in 0.6 s. A hit in that time does nothing, and a hit after it counts.
17. When I select a character in Play Mode, its green collider outline has the size from the Decisions table, and it doesn't move when the picture turns, bobs or shakes.
18. With Play Mode stopped, when I set `bobPixels` to 0 on `PlayerConfig.asset` and press Play, the painter doesn't bob. After the test I set it back to 2.
19. When I play the game from the menu to the Ending, every hit box, speed and time is the same as before this feature, and the older criteria about movement, attack, enemies, rooms and the boss still pass.
20. During all the checks above, the Console shows no errors or warnings.

## Edge cases

- **Hit in the middle of a flash:** the 0.15 s start again, as before.
- **The killing hit:** ducks, pots and the Grey disappear at once, without a flash. The painter goes straight to grey.
- **The painter dies in the middle of a step or a flash:** the picture stands at its normal height, without the flash.
- **Turning during a swing:** the painter turns, but the stroke stays on its side, as before.
- **The painter stands still on a moving platform:** no bob, because it isn't running.
- **The pot on the moving platform (Room 3):** it keeps its size, and it turns and shakes while it rides.
- **The painter is exactly above or below a pot:** the pot keeps the side it had.
- **The duck stops under the painter, pauses after a touch or waits at the gap:** no bob, and it keeps its side.
- **The duck jumps over the gap:** it faces the way it jumps, without a bob.
- **The painter falls into the gap in Room 2:** it comes back at the start facing right, with the orange-red flash.
- **A pot is hit while it shakes:** it goes on shaking in cream, and the shot comes on time.
- **A hit in the dark (Room 4):** the flash of the body is only visible inside the light. The eyes stay as they are.
- **The Grey is hit during a warning:** it blinks, but the pose, the brush and the colour of the eye stay, so the warning is still readable.
- **The Grey stands at a wall:** the brush may be drawn over the wall for a moment. That is only the picture.
- **Another hit box size in a config:** the stroke and the blobs are drawn as big as their hit boxes, whatever the config says.

## Examples

- Before: the painter at x = 0 facing right, a duck with 3 HP in front of it. I do: press J. After: a sky blue stroke for 0.1 s, the duck is cream for 0.15 s, has 2 HP and keeps walking.
- Before: a pot fires at 2.0 s. I do: watch it from 3.6 s on. After: it shakes from 3.6 s to 4.0 s, and then the next blob comes out.
- Before: the Grey has 12 HP and rests. I do: hit it, and again 0.3 s later. After: 11 HP. It blinks until 0.6 s after the first hit, and then a hit counts again.

## Out of scope

- Pictures for floors, walls, platforms, doors, backgrounds, the painting, the menu and the HUD (the next art steps). The painter's blue stands on the old grey rooms until then.
- Animation frames, squash and stretch, particles, paint splashes on walls (`splash`, `drip`), camera shake and hit pause.
- Sounds and music.
- Any change to HP, damage, speed, timing, jumps or hit boxes.
- Changing the camera. The plan tests the Pixel Perfect Camera, but the result is a decision for the step with the backgrounds.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/ArtStyle.md` (the palette and "For the build steps"), `Docs/Plans/characters.md`, and the scripts `PlayerController`, `PlayerAttack`, `Chaser`, `Shooter`, `PaintBlob` and `Boss`.

This spec replaces older lines about looks. Update them in the same task as the code, including their criteria, edge cases and examples:

- `player-movement`: the facing marker and the placeholder colours. The picture turns instead.
- `brush-attack`: the blue rectangle, the red player and the facing marker.
- `health-and-restart`: the red flash, the dark colour at 0 HP and the facing marker.
- `enemy-type-a` and `enemy-type-b`: the squares, their colours, the red flash and the square blobs. The duck and the pot now turn, and the shot warning is new.
- `room-02`: the red flash after a fall.
- `room-04`: the shape of the eyes, and the red flash in the dark.
- `boss`: the look, the red after a hit, the white eye, the dark eye at rest, and the brush.
