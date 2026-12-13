# Plan: Room 4, the Dark

**Spec:** Docs/Specs/room-04.md
**Branch:** task/room-04

## What already exists

- `Room03.unity`: the size, camera, HUD, player and enemies that Room04 starts from.
- Every sprite already uses a material that reacts to light, and every room has one Global Light 2D at full brightness. I tried a dark version in Play Mode before planning: darkness, a light on the player and glowing eyes all work.
- The grey background is the camera's background color, which ignores light. Room04 needs a background sprite instead.
- `RoomClear`: knows which enemies are dead, but only tells the door.
- `Health.Died`: raised once when the player or an enemy dies.
- `RoomConfig.rooms` and the `partArt` lists: a new room needs its name and its part of the painting.

## Tasks

### 1. The dark room

- **Files:** new Rooms/DarkRoom.cs, new Rooms/DarkRoomConfig.cs, RoomClear.cs (an event with the number of dead enemies), CLAUDE.md (the scene list), checks/room-04.cs, the specs main-menu, painting-reveal and room-clear-door (build list)
- **Scene or asset changes:** through the Unity CLI: DarkRoomConfig.asset, a material that ignores light for the eyes and the PaintBlob prefab, copy Room03 to Room04, the ledges, the door, the enemies and their eyes, the background sprite, the painter's light, Room04 in the build list after Room03
- **Covers criteria:** 1 to 11, 15
- **Check:** `room-04`: the light's radius and the room's brightness after every death, the brightness of real pixels inside and outside the circle, the jumps and the door
- **Not in this task:** shadows, flickering, changes to the enemies' behaviour

### 2. Into the game, with part 4 of the painting

- **Files:** checks/core-loop.cs, the specs room-03, painting-reveal and ending
- **Scene or asset changes:** Room04 in `rooms` on RoomConfig.asset, art for part 4 in PaintingReveal and Ending
- **Covers criteria:** 12, 13, 14, 16, 17
- **Check:** `core-loop` plays all four rooms, plus a screenshot of both painting screens
- **Not in this task:** art for part 5

Both tasks are built in one go. I play the finished room before I commit it.

## Risks

- **The PaintBlob prefab is shared with all rooms.** Its new material must look the same in a bright room. I compare its color there.
- **`RoomClear` is shared too.** After task 1, run `room-02`, `room-03` and `core-loop` again.
- **Too dark to be fun.** The numbers are in a config, so they are quick to change. I try it by hand.
- **The circle could look different on another screen or in the Windows build.** It is only checked in the Editor.

## Decisions made while planning

The agent chose the ideas for this room, as I asked. These are its choices for me to approve.

| Question | Choice | Why |
|---|---|---|
| What makes Room 4 different? | Darkness, with a light around the painter | Scary, and it shows the idea of the game: the painter brings the light |
| How is it fair? | Eyes and blobs always glow, and the next ledge is always inside the light | The player is never hurt by something invisible |
| What does killing enemies change? | The light grows, and the last kill lights up the room | Every fight makes the room less scary, so the reward is visible at once |
| How many enemies? | Three, as in Rooms 2 and 3 | The dark is already harder. Two Chasers could cost 2 HP at once |
| Is there a gap in the floor? | No | A hole that you can't see would be unfair |
| What does part 4 of the painting show? | A pond with a duck | Something calm after the scariest room |
