# Spec: Room 3, the Tower

## Goal

Room 3 turns the fight upwards. The door is high above the floor, and the only way up is over two platforms that never stop moving. Every jump needs good timing while the Shooters aim at you, which keeps the player "tense but in control" (Docs/HLD.md). A missed jump costs time, not health, so it stays fair. Only a living Chaser makes the floor dangerous. Clearing the room paints part 3, a big tree.

## Decisions

| Config field (RoomConfig) | Value | What it does |
|---|---|---|
| `platformSpeed` | 3 | Units per second a moving platform travels. The player runs at 7 |
| `platformWait` | 0.5 | Seconds it stands still at each end |

| Element | Decision |
|---|---|
| Scene | `Assets/_Game/Scenes/Room03.unity`, a copy of Room02 with the same size (22 × 11.5 inside) and the same fixed camera |
| Floor | One piece, top at y = −4, no gap. A fall always ends on the floor, and the fall itself costs no HP. Landing on a living Chaser costs 1 HP, like any touch |
| Player start | x = −9 on the floor |
| Right ledge | x 7 to 11, top at y = −1.5. The first step up. Nobody stands on it |
| Platform 1 | 3 wide, top at y = 0.5. Its centre moves between x = 4.1 and −4.1. It starts at the right end |
| Left ledge | x −11 to −7, top at y = 1.0 |
| Platform 2 | 3 wide, top at y = 3.5. Its centre moves between x = −4.1 and 4.1. It starts at the left end, so the two platforms always move in opposite directions |
| Top ledge | x 7 to 11, top at y = 4.25, with the door at its right end |
| Door | In the right wall: x 11 to 12, y 4.25 to 6.25 |
| The way up | Floor → right ledge → platform 1 → left ledge → platform 2 → top ledge. No jump skips from platform 1 to the top ledge (3.75 up, and a full jump is 3.5). A well-timed jump from platform 1 to platform 2 when they come close is allowed. It saves time after a fall, but the door still needs the Shooter on the left ledge dead |
| Enemies | One Chaser on the floor at x = 4. Shooter 1 on the left ledge at (−9.5, 1.5). Shooter 2 rides on platform 2, 1 unit right of its centre |
| Riding | A player on a moving platform moves with it. Standing still on it means staying on the same spot of the platform. Running adds the two speeds |
| Jumping from a platform | The player keeps the platform's speed until it lands, so a jump straight up comes down on the same spot, unless the platform stopped or turned in the meantime |
| Platforms and shots | Blobs fly through platforms and ledges, as in Rooms 1 and 2 |
| Room clear | All three enemies dead, in any order. Then the door opens after 0.5 s |
| Order of screens | ... → Room02 → painting (part 2) → Room03 → painting (part 3) → Ending. Since the room-04 spec, Room04 comes before the Ending |
| HP and death | As in Room 2: 3 HP at the start, and death restarts Room03 |
| Painting, part 3 | Sky and grass as in the other parts, and a tree from simple shapes: a brown trunk (#6B4A2F), a dark green crown (#3E8E41) and three red apples (#D8483A) |
| Ending | Every painted part in colour and the number of parts, "5 of 5" since the boss spec |

## Acceptance criteria

To start here quickly, open `Assets/_Game/Scenes/Room03.unity` and press Play.

1. When I open Room03 and press Play, I see the whole room: a full floor, three ledges, two moving platforms, one Chaser, two Shooters and a closed door at the top right. The player is at x = −9 with 3 HP.
2. When I watch the platforms, each one waits 0.5 s at its end, crosses 8.2 units at 3 units/s (about 2.7 s) and waits again. They move in opposite directions.
3. With the player on the floor, a full jump lands on the right ledge.
4. With platform 1 at its right end, a full jump to the left from the right ledge lands on it.
5. With the player standing still on platform 1, when it crosses the room, the player stays on the same spot of the platform (within 0.1 units), also when it stops and turns.
6. With the player on a platform that moves right, when I hold D, the player moves at 10 units/s. When I hold A, it moves left at 4 units/s.
7. With the player on a moving platform, when I press W without A or D, the player lands on the same spot of the platform (within 0.2 units).
8. With platform 1 at its left end, a jump lands on the left ledge. With platform 2 at its left end, a full jump from the left ledge lands on it.
9. With platform 2 at its right end, a jump from anywhere on its right two thirds lands on the top ledge. The ceiling stops the jump early, but there is room for it.
10. With the player on platform 1, no full jump reaches the top ledge.
11. With the Chaser dead, when the player falls from platform 2, it lands on the floor with the same HP. With the Chaser alive under the player, the landing costs 1 HP.
12. When I watch Shooter 2, it stays on the same spot of platform 2, and its blobs start at its own position.
13. With the player next to Shooter 2 on platform 2, two swings kill it while the platform moves.
14. With only two of the three enemies dead, when I wait 2 s, the door stays closed. 0.5 s after the last one dies, it opens.
15. When I finish Room02 and press Space after the wipe, Room03 loads.
16. When I finish Room03, the painting shows parts 1 and 2 in colour, wipes part 3 in 1.5 s and says "Part 3 of 5". Part 3 has a tree.
17. When I press Space after that wipe, Room04 loads (room-04 spec). Before Room 4 existed, the Ending came here with "3 of 5 parts painted".
18. With Play Mode stopped, when I set `platformSpeed` to 1 on `RoomConfig.asset` and press Play, the platforms move at 1 unit/s. After the test I set it back to 3.
19. When I play Room01 and Room02, everything behaves as before.
20. During all the checks above, the Console shows no errors or warnings.

## Edge cases

- **Running off a moving platform:** the player keeps the platform's speed in the air too, until it lands.
- **A platform's side touches the player in the air:** it pushes the player along. The space between a platform and a ledge is never smaller than 1.4 units, so the player (1 wide) can't be squeezed.
- **Jumping into the underside of a platform:** the player stops rising and falls, as under any platform.
- **The player dies on a platform:** it freezes where it is, and the platform moves on.
- **The room restarts:** both platforms start again from their first ends.
- **The Chaser is still alive when the player falls:** it waits on the floor under the player, as always. Killing it first makes the climb safer.
- **The Chaser while the player is high up:** it stays on the floor.
- **Keys held when the room loads:** Space doesn't swing the brush, and W doesn't jump, until it is pressed again.

## Examples

- Before: 3 HP, standing still on platform 1 at its right end. I do: nothing. After: about 3.2 s later I'm at the left end, on the same spot of the platform.
- Before: 2 HP, on platform 2, and I run off its edge. After: I'm on the floor with 2 HP and climb again.
- Before: on the left ledge, Shooter 1 is dead and platform 2 comes closer with Shooter 2 on it. I do: jump on and swing twice. After: Shooter 2 is gone.

## Out of scope

- Room 4 and the boss.
- Platforms that move up and down, fall or disappear.
- Fall damage in this room, checkpoints, and a camera that follows the player.
- The scary look, the colorful painter and real art (HA04).
- Sounds and scene transitions.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/Plans/room-03.md`, and the specs `room-02`, `player-movement`, `enemy-type-b`, `room-clear-door`, `painting-reveal` and `ending`.

This spec replaces some older lines. Update them in the same task as the code, including their criteria, edge cases and examples:
- `player-movement`: the player moves with a moving platform.
- `enemy-type-b`: a Shooter can ride on a platform.
- `room-02`, `painting-reveal` and `ending`: Room03 follows Room02, and the full game ends with "3 of 5".
- `main-menu`, `painting-reveal` and `room-clear-door`: the build list.
