# Plan: Characters with real art

**Spec:** Docs/Specs/characters.md
**Branch:** task/characters

## What already exists

- `painter`, `duck`, `paint-pot` and `grey` in `Assets/_Game/Art/Sprites/`, imported and logged. They have the size of the hit boxes. I tried them in the rooms without saving.
- The painter is a 1 × 1 square stretched to 1 × 1.5. The duck, the pot and the Grey's hit box have the scale 1 already, but the drawn body and eye of the Grey are stretched squares. `ShooterRider` in Room 3 undoes the scale of its platform and stays as it is, because the platform doesn't change yet.
- `PlayerController`, `Chaser` and `Shooter` each tint their own sprite red after a hit. `Boss` does the same with `Pose/Body`.
- `Boss` already leans, crouches, turns and colours its eye through `ShowPose`.
- `PlayerAttack` and `PaintBlob.Launch` stretch a square to the size of the hit box.
- `Glow.mat` ignores the light. The eyes in Room 4 and the blobs use it.
- Play tests for every room and the whole game. Some of them look for the old colours and for `EyeLeft`.

## How it will work

Every character gets a child object `Art` with the picture. The Rigidbody, the collider and the scripts stay on the parent, so the picture can turn, bob and shake while the hit box stays still. One small script, `CharacterArt`, does this for all four: turn, bob, shake, flash and blink. `PlayerController`, `Chaser`, `Shooter` and `Boss` only tell it what happens. The numbers stay in their configs.

## Tasks

### 1. The painter

- **Files:** new Core/CharacterArt.cs, a new small shader for the one-colour flash, PlayerController.cs, PlayerConfig.cs, new checks/characters.cs, checks/room-02.cs, the specs player-movement, health-and-restart and room-02, ArtStyle.md (`painter-grey`, and orange-red is also the painter's hit flash) and AssetLog.md
- **Scene or asset changes:** through the Unity CLI: `painter-grey.png` made in code from `painter.png`, the flash material, the new fields on PlayerConfig.asset. In all five rooms: the Player's scale becomes 1 and its collider 1 × 1.5, the SpriteRenderer moves from the Player to its new child `Art`, `FacingMarker` is removed, and `PainterLight` in Room 4 gets the scale 1
- **Covers criteria:** 2, 3, 8, 9, 18, and the painter's part of 1 and 17
- **Check:** `characters` measures the hit box, the side, the height of the bob, the flash and the grey picture. It also tests the older criteria that the new scale could break and that no checks file covers yet: player-movement 3, 9, 10, 14 and 18 to 20, and brush-attack 2, 3, 11 and 18. Then `core-loop`, `room-02`, `room-03`, `room-04` and `boss`, because the Player changes in every room
- **Not in this task:** the enemies, the stroke, animation frames

### 2. The duck and the paint pot

- **Files:** Chaser.cs, Shooter.cs, ChaserConfig.cs, ShooterConfig.cs, checks/characters.cs, checks/room-04.cs, the specs enemy-type-a, enemy-type-b and room-04, ArtStyle.md (`eyes-duck`, `eye-pot`, and cream is also the enemies' hit flash) and AssetLog.md
- **Scene or asset changes:** `eyes-duck.png` and `eye-pot.png` cut out of the finished pictures in code, the new fields on ChaserConfig.asset and ShooterConfig.asset, the SpriteRenderer of every duck and pot in Rooms 1 to 4 moves to a new child `Art`, and in Room 4 the new eyes are children of `Art` and replace `EyeLeft`, `EyeRight` and both `Eye` squares
- **Covers criteria:** 4 to 7, 12, and the enemies' part of 1 and 17
- **Check:** `characters` measures the sides, the flash, the shake and the times of the shots, and that every glowing pixel lies on an eye pixel, on both sides. It also tests enemy-type-a 4 to 8 and enemy-type-b 2 to 4. Then `room-02`, `room-03`, `room-04` and `core-loop`
- **Not in this task:** changes to when enemies walk, jump or shoot

### 3. The brush stroke and the blobs

- **Files:** PlayerAttack.cs, PaintBlob.cs, checks/characters.cs, the specs brush-attack and enemy-type-b, ArtStyle.md (the three pictures, and the exception that code scales them to the hit box) and AssetLog.md
- **Scene or asset changes:** the three pictures drawn in code, `BrushStroke` in all five rooms, `blob` on PaintBlob.prefab, a variant PaintBlobBoss.prefab with `blob-boss`, and the Boss in BossRoom uses the variant
- **Covers criteria:** 10, 11
- **Check:** `characters` measures that the stroke and the blobs are drawn as big as their hit boxes (1.5 × 1.2, 0.4 and 0.5). Then `core-loop`, `room-02`, `room-03`, `room-04` and `boss`
- **Not in this task:** paint splashes and drips when a blob bursts

### 4. The Grey

- **Files:** Boss.cs, BossConfig.cs, checks/characters.cs, checks/boss.cs, the spec boss, ArtStyle.md (`grey-eye`, `grey-brush`, cream is also the slam warning, and the brush rests on its back) and AssetLog.md
- **Scene or asset changes:** the eye (about 6 × 6 pixels, because the hood is only 7 wide there) and the brush (16 × 77) drawn in code, `blinkTime` on BossConfig.asset, and in BossRoom the picture on `Pose/Body` with the scale 1, the colour white and the feet on the floor, the eye with the scale 1 in the hood and the new child `Brush` behind the body
- **Covers criteria:** 13 to 16, and the Grey's part of 1 and 17
- **Check:** `boss` with the new colours and the blink, plus a screenshot of every pose. `characters` checks that the brush has no collider and that all 3 shots start at the bristles
- **Not in this task:** the painting on the wall, new attacks, other times

### 5. Camera test and the whole game

- **Files:** DevLog.md, ArtStyle.md (the result of the camera test, and the lines of "For the build steps" that are done)
- **Scene or asset changes:** none. I try the Pixel Perfect Camera without saving
- **Covers criteria:** 19, 20
- **Check:** every checks file runs again, also `core-loop` and `double-enter`, and the list of hit boxes, speeds and times from before task 1 is compared with the finished game. Two screenshots of the same moment, with and without the Pixel Perfect Camera, for you to compare
- **Not in this task:** changing the cameras

Each task leaves the game playable. You look at it and commit it before the next one starts.

## Risks

- **A hit box changes by accident.** The painter's scale is the biggest change, and it is in all five rooms. I write down every hit box, speed and time before task 1 and compare the hit boxes after every task.
- **The flash shader doesn't react to the light** and glows in Room 4. The check compares the flash inside and outside the painter's light.
- **The bob looks nervous**, because the painter runs fast. The numbers are in the config, so they are quick to change. You decide in Play Mode.
- **Old checks look for old colours.** I change them only where this spec changes the look, and never a number or a tolerance.
- **The dark enemies are hard to see on the old grey rooms.** They were fine in my test. The backgrounds come in the next step.
- **A pixel isn't a whole number of screen pixels in the rooms** (2.5 at Full HD), so some pixels look wider than others. Task 5 tests what the Pixel Perfect Camera does about it.

## Decisions made while planning

I asked five questions. These are your answers:

| Question | Answer | Why |
|---|---|---|
| Which colour does a hit flash have? | Enemies cream, the painter orange-red | You see at once whether you hit something or got hit |
| How does the Grey show its 0.6 s of protection? | It blinks | Its pose stays visible, so the next warning is still readable |
| What does the painter look like at 0 HP? | Its colour goes away | It fits the story, and it stays visible on dark walls |
| How much do the pictures move? | A bob while walking and a shake before a shot | It looks alive without animation frames. The shake also makes the shots fairer |
| Do the stroke and the blobs get their art now? | Yes | The fights look finished, and the scripts are only changed and tested once |

These smaller choices are mine, for you to approve:

| Choice | Why |
|---|---|
| The size and speed of the bob, the shake and the blink | A first try. You can judge them only in Play Mode |
| While the Grey rests, its hood is empty | The old dark eye would be invisible in the near-black hood anyway |
| The Grey carries its brush on its back while it rests, not in front like a staff | In front it covers the eye. I drew all the poses with the real picture |
| The big brush is always behind the body | It never hides a warning, and it doesn't look like the part that hits |
