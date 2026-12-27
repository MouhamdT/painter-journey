# Spec: Room 2, the gap

## Goal

Room 2 comes after the first painting screen. It's harder than Room 1 because the floor has a hole in the middle: the player has to choose when to jump while two Shooters fire and the Chaser jumps across to reach them. Clearing it paints part 2 of the painting. This makes the core loop from Docs/HLD.md ("Enter room → fight → clear → reveal part of the painting") run twice for the first time.

## Decisions

| Config field | Value | What it does |
|---|---|---|
| `PlayerConfig.fallDamage` (new) | 1 | HP lost when the player falls below `fallResetY` (−10) |
| `ChaserConfig.jumpWarning` (new) | 0.4 | Seconds the Chaser stands at the edge before it jumps |
| `ChaserConfig.jumpHeight` (new) | 1.5 | How high its jump over the gap goes, in units |
| `ShooterConfig.blobSpeed` (changed from 5) | 3.5 | Units per second. Both rooms share it, so Room 1's shots are slower too |
| `RoomConfig.rooms` (new) | Room01, Room02 | The rooms in order. Room number = part number of the painting |

| Element | Decision |
|---|---|
| Scene | `Assets/_Game/Scenes/Room02.unity`, made from a copy of Room01, but bigger: 22 wide and 11.5 high inside (x −11 to 11, y −4 to 7.5) instead of 16 × 8 |
| Camera | Zoomed out so the whole room is on screen: orthographic size 6.75 at (0, 1.75). It doesn't move |
| Player start | x = −9, on the left floor |
| Door | In the right wall, on the floor: x 11 to 12, y −4 to −2 |
| Gap | 3 wide, from x = −5 to x = −2. The left floor runs from the left wall to −5, the right floor from −2 to the door. The floor top stays at y = −4 |
| Low platform | x −0.5 to 2.5, top at y = −1.5 (the same height as in Room 1) |
| Step platform | x 4.5 to 7, top at y = −1.5. Nobody stands on it. It's the way up to the high platform |
| High platform | x 8 to 11, top at y = 1.0. It's 2.5 above the step, and a full jump is 3.5 |
| Enemies | One Chaser on the right floor at x = 5, so it notices the player at x = −1, right after the gap. Shooter 1 on the low platform at (1, −1). Shooter 2 on the high platform at (9.5, 1.5), about 9 units from Shooter 1. They use the existing configs |
| Falling into the gap | Below y = −10 the player goes back to the start, loses 1 HP and flashes orange-red. Dead enemies stay dead |
| Falling at 1 HP | The player dies at the start position and Room02 restarts after 1 s, like any death |
| Chaser at the gap | It walks on the floor and jumps only over the gap, never onto a platform. When the player is on the other side, it walks to the edge (x = −1.5 or −5.5, its whole body on the floor), stands still for 0.4 s as a warning, then jumps across at its normal speed (4) and lands on the other edge 1.0 s later. It can jump back the same way. In Room01 it acts as before |
| Which side the player is on | The piece of floor closest to the player's x, at any height. If the player changes side during the warning, the Chaser doesn't jump |
| Chaser in the air | Touching it costs 1 HP, and the brush hits it. Neither stops its jump |
| Blobs and the gap | Blobs fly over the gap and down into it. They disappear below the screen, so none keep flying forever |
| Room clear | All three enemies dead, in any order. Then the door opens after 0.5 s, as in Room 1 |
| Order of screens | MainMenu → Room01 → painting (part 1) → Room02 → painting (part 2) → Ending. Since the room-03 spec, Room03 comes before the Ending |
| HP in Room 2 | The player starts with 3 HP, because every room starts fresh |
| Death | Restarts the room the player is in. Room 1 and its part of the painting aren't lost |
| Painting, part 2 | Panel 2 gets the same sky and grass as panel 1, plus a small house from simple shapes: cream walls (#F0DFB8), a brick-red roof (#B5523B) and a brown door (#5A3E2B). The same brush wipe uncovers it. Panel 1 is already in colour |
| Ending | Every painted panel in colour and the number of parts, "5 of 5" since the boss spec |
| Opening a screen directly | PaintingReveal and Ending opened on their own in the Editor show `PaintingConfig.revealedPart` (1), as before |

## Acceptance criteria

To start here quickly, open `Assets/_Game/Scenes/Room02.unity` and press Play.

1. When I open Room02 and press Play, I see the whole room with a hole in the floor from x = −5 to −2, three platforms (the high one touches the right wall), one Chaser, two Shooters and a closed door. The player is at x = −9 with 3 HP.
2. With the player at the left edge (x = −5), when I hold D and W for a full jump, the player lands on the low platform and loses no HP from the Chaser.
3. With the player on the low platform, when I jump right, I can land on the step, and a full jump from the step lands on the high platform.
4. With the player at 3 HP, when it falls into the gap, about 0.7 s later it is back at x = −9 with 2 HP and flashes orange-red.
5. With the player at 1 HP, when it falls into the gap, it dies, and Room02 (not Room01) restarts about 1 s later with 3 HP, all three enemies and a closed door.
6. With one enemy already dead, when the player falls into the gap and survives, that enemy stays dead.
7. With the player standing on the left floor after the Chaser noticed it, when I wait, the Chaser walks to x = −1.5, stands still for 0.4 s, jumps 1.5 high over the gap, lands at x = −5.5 about 1.0 s later and keeps chasing at 4 units/s.
8. With the Chaser on the left floor, when the player goes back to the right side, the Chaser jumps back the same way. With the player on a platform, it stands under the player and never jumps up.
9. With the player standing still at its start, when I wait, both Shooters fire every 2 s from 2 s on, and the blobs arrive at least 0.5 s apart, so I can swat each one.
10. When a blob flies down into the gap, it is gone within 4 s.
11. With only two of the three enemies dead, when I wait 2 s, the door stays closed. 0.5 s after the last one dies, the door opens.
12. When I finish Room01 and press Space after the wipe, Room02 loads (not the Ending).
13. When I finish Room02, the painting screen shows panel 1 already in colour, wipes panel 2 from top to bottom in 1.5 s, and then says "Part 2 of 5". Panel 2 has a house.
14. When I press Space after that wipe, Room03 loads (room-03 spec). Before Room 3 existed, the Ending came here with "2 of 5 parts painted".
15. With the Ending reached, when I go back to the menu and press Start, Room01 loads, and clearing it shows "Part 1 of 5" again with panel 2 grey.
16. With Play Mode stopped, when I set `fallDamage` to 2 on `PlayerConfig.asset` and fall into the gap at 3 HP, the player has 1 HP left. After the test I set it back to 1.
17. When I play Room01, the Chaser, the Shooter and the door behave as before.
18. During all the checks above, the Console shows no errors or warnings.

## Edge cases

- **Falling while the flash from another hit is running:** both hits count, and the flash starts again.
- **Dead while falling:** the player is frozen in the air, so it doesn't fall and loses nothing more.
- **A blob hits the player at the start position after a fall:** it counts. The player can dodge or swat it.
- **The last enemy dies while the player is falling:** the player goes back to the start with 1 HP less, and the door opens as usual.
- **The Chaser touches the player in the air:** the player loses 1 HP, and the Chaser finishes its jump. It can't hurt again until its 1 s pause is over.
- **The Chaser is killed in the air:** it disappears there.
- **The player falls while the Chaser is on the left floor:** the player still comes back at x = −9, and the Chaser keeps chasing. If it stands right there, its touch counts.
- **The player lands on the Chaser after a short jump:** it costs 1 HP, as any touch does.
- **Space held into Room02 from the painting screen:** the player doesn't swing the brush until Space is pressed again.

## Examples

- Before: 3 HP, standing at x = −5, the Chaser arriving at its edge, x = −1.5. I do: a full jump to the right. After: I fly over the Chaser and land on the low platform next to Shooter 1, still at 3 HP.
- Before: standing at x = −8, the Chaser at x = −1.5. I do: nothing. After: it stands still for 0.4 s, jumps over the gap and comes at me.
- Before: 2 HP, one Shooter dead. I do: walk into the gap. After: I'm back at x = −9 with 1 HP, and that Shooter is still gone.
- Before: Room02 cleared. I do: walk through the door. After: the painting shows part 1 in colour and paints part 2 with the house.

## Out of scope

- Rooms 3 and 4 and the boss.
- A bigger Room 1, and a camera that follows the player.
- Moving platforms, spikes and new enemy types.
- A Chaser that jumps onto platforms or falls into the gap.
- Saving the game, or continuing from Room 2 after going back to the menu.
- The scary look of the rooms, the colorful painter and real art for the painting (HA04). Room 2 uses the same grey shapes as Room 1.
- Sounds and scene transitions.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/Plans/room-02.md`, and the specs `player-movement`, `health-and-restart`, `enemy-type-a`, `enemy-type-b`, `room-clear-door`, `painting-reveal` and `ending`.

This spec replaces some older lines. Update them in the same task as the code:
- `player-movement` and `health-and-restart`: a fall now costs HP.
- `enemy-type-a`: the Chaser can jump over a gap.
- `enemy-type-b`: blobs fly at 3.5.
- `painting-reveal` and `ending`: the part number comes from the last cleared room, and the next screen can be a room.
