# Plan: Room 2, the gap

**Spec:** Docs/Specs/room-02.md
**Branch:** task/room-02

## What already exists

- `Room01.unity`: the walls, door, HUD, player and enemies that Room02 starts from.
- `RoomClear`: opens the door when every enemy in its list is dead. A list of three already works.
- `RoomRestart`: reloads the active scene, so it already works in Room02.
- `RoomBounds`: marks what stops a blob.
- `PlayerController.ResetToStart()`: puts a fallen player back at the start, with no damage yet.
- `Chaser`: a kinematic body that ignores gravity, so today it would float over the gap.
- `Door`: always loads PaintingReveal. `PaintingReveal` always loads the Ending. Both names are constants.
- `PaintingConfig.revealedPart`: always 1 today.

## Tasks

### 1. The Room02 scene

- **Files:** CLAUDE.md (the scene list)
- **Scene or asset changes:** through the Unity CLI: copy Room01 to Room02, split the floor, move and add the platforms, add the second Shooter, put all three enemies in RoomClear, add a trigger with RoomBounds below the screen that catches blobs, add Room02 to the build list after Room01
- **Covers criteria:** 1, 2, 3, 9, 10, 11
- **Check:** new playtest `room-02`, started from Room02: positions, both jumps, shot times, blobs gone, door
- **Not in this task:** fall damage, changes to the Chaser, getting to Room02 from Room01

### 2. A fall costs 1 HP

- **Files:** PlayerConfig.cs, PlayerController.cs, the specs player-movement and health-and-restart
- **Scene or asset changes:** `fallDamage` 1 on PlayerConfig.asset
- **Covers criteria:** 4, 5, 6, 16
- **Check:** `room-02`: HP and position after a fall at 3 HP and at 1 HP, the restarted scene, a dead enemy stays dead
- **Not in this task:** invulnerability after a fall, checkpoints

### 3. The Chaser jumps the gap, and slower shots

- **Files:** Chaser.cs, ChaserConfig.cs, ShooterConfig.cs, the specs enemy-type-a and enemy-type-b
- **Scene or asset changes:** `jumpWarning` 0.4 and `jumpHeight` 1.5 on ChaserConfig.asset, `blobSpeed` 3.5 on ShooterConfig.asset. In Room02, the Chaser gets references to both floor colliders. In Room01 the list stays empty
- **Covers criteria:** 7, 8, 9, 10, 17
- **Check:** `room-02`: the time it stands at the edge, the height and length of the jump, where it lands, the jump back, and that it stays down when the player is on a platform
- **Not in this task:** jumping onto platforms, falling, a warning animation

### 4. A bigger room

- **Files:** none of the game code
- **Scene or asset changes:** in Room02: the camera, floors, walls, ceiling, door, platforms (one new), the player's start and the enemies' positions
- **Covers criteria:** 1, 2, 3, and all the others again at the new positions
- **Check:** `room-02` with the new positions, plus a picture of the room
- **Not in this task:** Room01, a moving camera

### 5. From room to room

- **Files:** new Core/RunProgress.cs, RoomConfig.cs, Door.cs, PaintingConfig.cs, PaintingReveal.cs, EndingScreen.cs, the specs painting-reveal and ending, checks/core-loop.cs
- **Scene or asset changes:** `rooms` on RoomConfig.asset, the RoomConfig reference on the doors and on PaintingReveal
- **Covers criteria:** 12, 15, and the numbers in 13 and 14
- **Check:** `core-loop` plays Room01, the painting, Room02, the painting and the Ending. Its last expected text changes from "1 of 5" to "2 of 5", because the spec changed
- **Not in this task:** saving, the house, a list of scenes for the boss

`RunProgress` holds one number in memory: how many parts are painted. The door sets it from the room's place in `rooms`. The project starts Play Mode without a domain reload, so the number must be reset when Play Mode starts. Otherwise an old run would leak into the next test.

### 6. Part 2 of the painting

- **Files:** PaintingReveal.cs, EndingScreen.cs
- **Scene or asset changes:** art for part 2 (sky, grass, house) in PaintingReveal and Ending. Painted parts show in full, the new part is uncovered by the wipe, later parts stay grey
- **Covers criteria:** 13, 14, 15
- **Check:** `core-loop` checks which parts are visible on both visits, plus a screenshot of each screen for me to look at
- **Not in this task:** art for parts 3 to 5

## Risks

- **The player, the Chaser and the door are shared with Room01.** After every task, run `core-loop` again. After task 5, also run `double-enter`.
- **`core-loop` gets longer** and may need a higher time limit than the default in `run.sh`.
- **Two Shooters firing at the same moment** could feel unfair. In the bigger room the blobs arrive about 0.5 s apart or more. I try it by hand after task 4.
- **The jump was only checked on paper.** Tasks 1 and 4 measure it in Play Mode.

## Decisions made while planning

| Question | My answer | Why |
|---|---|---|
| What makes Room 2 different? | A gap in the floor | It's new and changes how you fight |
| What does a fall cost? | 1 HP and back to the start | A mistake hurts but doesn't end the run |
| What does the Chaser do at the gap? | First: it stops at the edge and waits. After playing task 2: it jumps over the gap to me, but not onto platforms | Waiting was too passive. The platforms stay a safe place |
| How big is the room? | After playing task 3: 22 units wide instead of 16, with everything on screen | The Shooters and the Chaser were too close together, so it was hard to reach them |
| How fast are the shots? | 3.5 instead of 5, in both rooms | The Chaser got harder, so the shots got easier to dodge |
| Which enemies? | One Chaser and two Shooters | Harder than Room 1 but fair. Two Chasers on one edge could cost 2 HP at once |
| What does part 2 of the painting show? | Sky and grass with a small house | Each part should add something new |
