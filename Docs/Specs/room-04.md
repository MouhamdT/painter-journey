# Spec: Room 4, the Dark

## Goal

Room 4 is the scariest room. It's almost black, and the player only sees a circle of warm light around the painter. Enemies wait in the dark as glowing eyes. The painter brings the light back: the circle grows with every enemy that dies, and the last one lights up the whole room. This is the idea of the game in one room (Docs/HLD.md: dark, scary rooms, and a painter who brings the color). It stays fair, because everything that can hurt the player glows. Clearing the room paints part 4, a pond with a duck.

## Decisions

| Config field (DarkRoomConfig, new) | Value | What it does |
|---|---|---|
| `darkness` | 0.01 | Brightness of the room outside the circle (1 is a normal room) |
| `lightRadius` | 6 | Radius of the painter's light at the start, in units |
| `fullLightRadius` | 2.5 | Up to this distance the light has full brightness. Then it fades to nothing at the radius |
| `lightPerEnemy` | 2 | How much the radius grows when an enemy dies |
| `lightChangeTime` | 0.5 | Seconds every change of the light takes |

| Element | Decision |
|---|---|
| Scene | `Assets/_Game/Scenes/Room04.unity`, a copy of Room03 with the same size and the same fixed camera. No moving platforms |
| Wall | The cellar, `bg-room04`, since the backgrounds spec. It reacts to the light. The floor and the ledges have a light line on top |
| Floor | One piece, top at y = −4, no gap. The player starts at x = −9 |
| First ledge | x −6 to −3, top at y = −1.5. Nobody stands on it |
| Middle ledge | x −1 to 2, top at y = 1.0 |
| High ledge | x 5.5 to 11, top at y = 3.5 |
| Door | On the floor in the right wall: x 11 to 12, y −4 to −2, as in Room 2 |
| Enemies | One Chaser on the floor at x = 2, so it notices the player at x = −4. Shooter 1 on the middle ledge at (0.5, 1.5). Shooter 2 on the high ledge at (9.5, 4) |
| The painter's light | A round, warm light (#FFF0D0) that follows the player. It isn't blocked by ledges |
| What glows in the dark | The Chaser's two yellow eyes (#F2D27A), one orange eye (#E0603A) on each Shooter, and every blob. The eyes are exactly the eyes of the pictures, and they turn, bob and shake with them (characters spec). They are visible everywhere. The HP pips are not affected either |
| Growing light | 6 at the start, 8 after the first enemy, 10 after the second |
| The last enemy | The whole room becomes as bright as a normal room, while the door opens. The painter's own light fades, because it isn't needed any more |
| The player dies | The circle of light closes in 0.5 s. After 1 s the room restarts, dark again |
| Finding the way | From the edge of each ledge, the next one is close enough to be inside the first circle of light |
| Order of screens | ... → Room03 → painting (part 3) → Room04 → painting (part 4) → Ending. Since the boss spec, BossRoom comes before the Ending |
| HP, falls and death | As in Room 3: 3 HP at the start, a fall costs no HP, death restarts Room04 |
| Painting, part 4 | Sky and grass as in the other parts, a blue pond (#3F8FC4) in the grass, and a white duck (#F5F5F0) with an orange beak (#E8A33D) on it |
| Ending | Every painted part in colour and the number of parts, "5 of 5" since the boss spec |

## Acceptance criteria

To start here quickly, open `Assets/_Game/Scenes/Room04.unity` and press Play.

1. When I open Room04 and press Play, the room is almost black. I see a circle of light around the player at x = −9, two yellow eyes on the floor, two orange eyes higher up and the 3 HP pips.
2. When I run, the light moves with the player.
3. With the player at the start, the light's radius is 6. A place on the wall 8 units away is almost black, and one 2 units away has its full brightness (since the backgrounds spec the wall is a picture).
4. When the first enemy dies, the radius grows to 8 in 0.5 s. When the second one dies, it grows to 10.
5. When the last enemy dies, the whole room is as bright as Room 3 after 0.5 s: the cellar and the floor have their real colours. The door opens at the same time.
6. When a Shooter fires, its blob is clearly visible the whole way, also outside the circle.
7. With the player on the floor, a full jump lands on the first ledge. From there a full jump lands on the middle ledge, and from its right edge a full jump lands on the high ledge.
8. With the player at the right edge of the first ledge, the left end of the middle ledge is inside the circle of light, and I see its light line. The same is true from the middle ledge to the high ledge.
9. When the Chaser notices the player, its eyes move with it. When an enemy dies, its eyes disappear with it.
10. When the player dies, the light goes out in 0.5 s, and Room04 restarts about 1 s after the death with a radius of 6 and all three enemies.
11. With only two of the three enemies dead, when I wait 2 s, the door stays closed and the room stays dark.
12. When I finish Room03 and press Space after the wipe, Room04 loads.
13. When I finish Room04, the painting shows parts 1 to 3 in colour, wipes part 4 in 1.5 s and says "Part 4 of 5". Part 4 has a pond with a duck.
14. When I press Space after that wipe, BossRoom loads (boss spec). Before the boss existed, the Ending came here with "4 of 5 parts painted".
15. With Play Mode stopped, when I set `lightRadius` to 3 on `DarkRoomConfig.asset` and press Play in Room04, the circle is half as wide. After the test I set it back to 6.
16. When I play Rooms 1 to 3, they look and behave as before.
17. During all the checks above, the Console shows no errors or warnings.

## Edge cases

- **Two enemies die at the same moment:** the light grows for both.
- **An enemy dies while the light is still growing:** the light goes on from its current size to the new one, without a jump.
- **The last enemy dies just before the player does:** the player is dead, so the painter's light goes out, but the room stays bright until it restarts.
- **The player dies while the light is growing:** it goes out from its current size.
- **A hit by the brush in the dark:** the cream flash of the enemy is only visible inside the circle. Its eyes stay visible.
- **Keys held when the room loads:** Space doesn't swing the brush, and W doesn't jump, until it is pressed again.

## Examples

- Before: 3 HP at the start, black around me, two yellow eyes far away on the floor. I do: walk right. After: at x = −4 the eyes start to come closer.
- Before: radius 6, Shooter 1 in front of me. I do: two swings. After: its eye is gone, and half a second later I see 8 units far.
- Before: two enemies dead, radius 10. I do: kill the last one. After: the whole room lights up, and the door opens.

## Out of scope

- The boss.
- Eyes, darkness or the painter's light in other rooms.
- Shadows behind walls, flickering light and sounds. Real art comes in HA04.
- New enemy types, or enemies that avoid the light.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/Plans/room-04.md`, and the specs `room-03`, `enemy-type-a`, `enemy-type-b`, `room-clear-door`, `painting-reveal` and `ending`.

This spec replaces some older lines. Update them in the same task as the code, including their criteria, edge cases and examples:
- `room-03`, `painting-reveal` and `ending`: Room04 follows Room03, and the full game ended with "4 of 5" until the boss was added.
- `main-menu`, `painting-reveal` and `room-clear-door`: the build list.
