# Plan: Room 3, the Tower

**Spec:** Docs/Specs/room-03.md
**Branch:** task/room-03

## What already exists

- `Room02.unity`: the size, camera, HUD, door, player and enemies that Room03 starts from.
- `RoomConfig.rooms`: the order of the rooms. `Door`, `PaintingReveal` and `EndingScreen` already follow it, so a new room needs only its name there.
- `PaintingReveal.partArt` and `EndingScreen.partArt`: one art object per part. Part 3 is added to both lists.
- `Chaser` without a list of floors: walks on one floor and never jumps, as in Room01.
- `Shooter`: fires from its own position, so it can ride on a platform without new code.
- `PlayerController`: sets the sideways speed from the keys alone, so today a platform would slide away under the player.

## Tasks

### 1. The tower with moving platforms

- **Files:** new Rooms/MovingPlatform.cs, RoomConfig.cs, CLAUDE.md (the scene list), checks/room-03.cs, the specs enemy-type-b, main-menu, painting-reveal and room-clear-door (build list)
- **Scene or asset changes:** through the Unity CLI: copy Room02 to Room03, build the floor, ledges, platforms and the high door, place the enemies, add Room03 to the build list after Room02, `platformSpeed` 3 and `platformWait` 0.5 on RoomConfig.asset
- **Covers criteria:** 1, 2, 3, 10, 11, 12, 14, 18
- **Check:** `room-03`: positions, platform speed and waits, the first jump, the door
- **Not in this task:** riding a platform, vertical platforms

### 2. The player rides a platform

- **Files:** PlayerController.cs, the spec player-movement
- **Scene or asset changes:** none
- **Covers criteria:** 4 to 9, 13, 19
- **Check:** `room-03`: the spot on the platform during a crossing, running with and against it, a jump straight up, and the whole way up to the door
- **Not in this task:** changes to the jump or the running speed

### 3. Into the game, with part 3 of the painting

- **Files:** checks/core-loop.cs, the specs room-02, painting-reveal and ending
- **Scene or asset changes:** Room03 in `rooms` on RoomConfig.asset, art for part 3 in PaintingReveal and Ending
- **Covers criteria:** 15, 16, 17, 19, 20
- **Check:** `core-loop` plays all three rooms, plus a screenshot of both painting screens
- **Not in this task:** art for parts 4 and 5

The three tasks are built in one go, because I asked to test and review once per room. I play the finished room before I commit it.

## Risks

- **The player's movement is shared with Rooms 1 and 2.** The speed a platform adds must be exactly 0 on normal ground. After task 2, run `core-loop` and `room-02` again.
- **The player could slide or shake on a platform**, because the platform and the player move in different updates. The check measures the spot on the platform the whole way.
- **Waiting for a platform could get boring.** A platform can be caught on its way, not only at its end. I try it by hand.
- **Shooter 2 moves, so the two shots don't always arrive at the same distance from each other.** I try by hand whether that feels fair.
- **`core-loop` gets longer** and needs a higher time limit.

## Decisions made while planning

I asked the agent to choose the ideas for this room, with the concept of the game in mind. It proposed the Tower before planning, and these are its choices for me to approve.

| Question | Choice | Why |
|---|---|---|
| What makes Room 3 different? | Climbing on moving platforms to a door at the top | Rooms 1 and 2 are won on the floor. Here the fight goes up |
| What does a fall cost? | Only time. The player lands on the floor | Losing HP and the climb together would be too much |
| Does the player keep the platform's speed in a jump? | Yes | Without it, a jump straight up would miss the platform |
| What is new about the enemies? | One Shooter rides on a platform | A moving target, with the two enemy types the game already has |
| How high are the upper levels? | 0.25 to 0.75 lower than first planned | In the first build the player's head hit the ceiling and the last jump was cut short |
| Do platforms move up and down? | No, only sideways | A platform coming down could squeeze the player |
| What does part 3 of the painting show? | A big tree with red apples | It stands next to the house and adds something new |
