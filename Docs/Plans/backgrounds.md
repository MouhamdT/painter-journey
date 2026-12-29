# Plan: Backgrounds and the painting with real art

**Spec:** Docs/Specs/backgrounds.md
**Branch:** task/backgrounds (it already has the seven pictures)

## What already exists

- The seven finished pictures in `ArtSource/`, in game size and only in palette colours. I tried each one in its scene without saving.
- Rooms 1 to 3 have no wall object, only the grey camera colour. Room 4 has the plain `BackWall`. BossRoom has the landscape made of squares, and `ColorReturn` gives it its colour back.
- `PaintingReveal` uncovers one of five art objects with a mask. `EndingScreen` switches the five art objects on. Both work with any picture, so the five parts can become five cut pictures without new code.
- `ColorReturn` changes the colour of plain squares. A picture can't lose its colour that way.
- `SpriteFlash.shader`, my earlier small shader that reacts to the light. The new one is built the same way.
- Play tests for every room, the boss and the whole game.

## How it will work

Each room gets one object `Background` with its picture, behind everything else. The painting is one grey picture with five coloured parts over it. In the boss room, one small shader mixes the grey and the coloured picture, and `ColorReturn` tells it how much. Nothing with a hit box is moved or resized.

## Tasks

### 1. Rooms 1 to 3

- **Files:** new checks/backgrounds.cs, the spec player-movement (camera), ArtStyle.md and AssetLog.md
- **Scene or asset changes:** through the Unity CLI: `bg-room01` to `bg-room03` imported. In Rooms 1 to 3: the object `Background`, the camera colour, and a light line as a child of each floor and platform. In Room 1 also the camera size and four plain pieces outside the walls, without a collider
- **Covers criteria:** 1 to 4 for these rooms
- **Check:** `backgrounds` measures the places and sizes, the line, the gap and the camera. I compare every hit box with a list from before the task. Then `core-loop`, `room-02`, `room-03` and `characters`
- **Not in this task:** Room 4, pictures for platforms or doors

### 2. Room 4

- **Files:** checks/backgrounds.cs, checks/room-04.cs, the spec room-04, AssetLog.md
- **Scene or asset changes:** `bg-room04` imported and put on `BackWall` with scale 1 and the same material, and the light lines
- **Covers criteria:** 7, 8, and 1 and 2 for Room 4
- **Check:** `room-04` and `backgrounds`. `room-04` compares the wall with the picture's own colours instead of the old plain grey
- **Not in this task:** changes to the light or the darkness

### 3. Menu, painting screen and Ending

- **Files:** EndingScreen.cs (golden frame at 5 of 5), checks/backgrounds.cs, checks/core-loop.cs, the specs main-menu, painting-reveal, ending, and room-02 to room-04 (the placeholder parts), ArtStyle.md and AssetLog.md
- **Scene or asset changes:** `bg-studio` imported. Made in code from the finished painting: `painting-grey`, `painting-part1` to `painting-part5`, `painting-frame` and `painting-frame-gold`. In the three scenes: the studio, the camera size and colour, and the new painting instead of the squares. The part objects keep their names
- **Covers criteria:** 9 to 12
- **Check:** `backgrounds` measures the sizes, the parts and the two frames. Then `core-loop` and `double-enter`, and a screenshot of each screen for you
- **Not in this task:** the look of texts and buttons, the credits

### 4. The boss room

- **Files:** ColorReturn.cs, a new small shader, checks/backgrounds.cs, checks/boss.cs, the spec boss, ArtStyle.md and AssetLog.md
- **Scene or asset changes:** `bg-hall` and `painting` imported, the material for the shader. In BossRoom: the hall, the painting with its frame, the light line, and the old landscape removed
- **Covers criteria:** 13, 14, and 2 for this room
- **Check:** `boss` measures the colour at 12, 6 and 0 HP and after a restart, at places inside the painting. Then `characters` (the Grey) and `core-loop`
- **Not in this task:** changes to the fight

### 5. Even pixels and the whole game

- **Files:** checks/backgrounds.cs, ArtStyle.md (the finished lines of "For the build steps") and DevLog.md
- **Scene or asset changes:** the Pixel Perfect Camera in Rooms 2 to 4 and BossRoom
- **Covers criteria:** 5, 6, 15, 16
- **Check:** every checks file runs again, and all hit boxes, speeds and times are compared with the list from before task 1. Two screenshots of the same moment, with and without the camera, for you
- **Not in this task:** other camera moves or effects

Each task leaves the game playable. You look at it and commit it before the next one starts.

## Risks

- **Older checks measure places that change.** I change them only together with the spec, and never a tolerance or a time:
  - `core-loop`: the wipe is over part 2 at x −1.98 with its top at y 3.41 and is 5.94 high. Before: −2, 3.5 and 6.
  - `boss`: the two places for sky and grass move into the smaller painting.
  - `room-04`: the wall is compared with the picture, and the ledges are found by their light line.
- **The Pixel Perfect Camera is only tested on a frozen picture so far.** It could disturb the moving platforms, the light in Room 4 or the checks that read the screen. That's why it is the last task. If it causes problems, I show them to you and we decide again.
- **The colour in the boss room could come back unevenly**, because Unity mixes transparent pictures differently from colours. The shader mixes the colours directly, and the check wants half of the colour at 6 HP.
- **A thin line between two parts of the painting.** The parts are cut at whole pixels, and the check looks at the borders.
- **The dark duck on the dark walls** of Rooms 2 and 3. It was visible in the test pictures, but I haven't seen it moving. You judge that in Play Mode.

## Decisions made while planning

I asked four questions. These are your answers:

| Question | Answer | Why |
|---|---|---|
| Which frame does the painting get? | The old carved grey one, and golden on the Ending when all 5 parts are painted | It fits the house, and finishing the game gets a small extra reward |
| How should the pixels look in Rooms 2 to 4 and the boss room? | Even, a little soft | All pixels are equally big, and the room still fills the screen |
| Does the camera in Room 1 move back a little? | Yes | One art pixel is exactly 3 screen pixels, so it is really sharp |
| How do the platforms stay visible on the darker walls? | A light line on top | You always see where you can stand, also in the dark room |

These smaller choices are mine, for you to approve:

| Choice | Why |
|---|---|
| The painting is smaller in the boss room than the old landscape and hangs in a frame | The style guide says so, and it fits exactly between the curtains |
| The grey painting already shows all five parts, also in the menu | The style guide says so. The player sees what is missing, and the colour is the reward |
| The colour in the boss room fades in over the whole painting, as today | It is the rule of the boss spec, and it shows the boss's HP |
| The thicker walls in Room 1 are only pictures | No hit box changes |
