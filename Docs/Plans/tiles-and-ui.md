# Plan: Last pictures and the font

**Spec:** Docs/Specs/tiles-and-ui.md
**Branch:** task/tiles-and-ui

## What already exists

- Drafts of all pictures, made by one Python script with one function for each picture. I chose the dark stones from mock-ups of Rooms 1 and 3 and the menu.
- Floors, walls and platforms: one white square, coloured and stretched by its scale, with a `BoxCollider2D` of 1 × 1. Every floor and platform has a child `LightLine`.
- `Door` with the child `ClosedBlock`. The script turns them on and off, so only the pictures change.
- `PaintBlob` knows when it hits the room and plays `blob-splash` there.
- `HealthHud` copies one template for each HP and gives it a colour. `MenuButton` changes the colour of the text.
- TextMesh Pro in all scenes, with its standard font.
- The font "Not Jam Novel 13" as a zip. Its file has all characters of the game except "…".
- Play tests for every room, the boss, the characters, the backgrounds, the sound and the whole game.

## Tasks

### 1. Stones for walls, floors and platforms

- **Files:** `ArtSource/tiles.py`, `checks/tiles-and-ui.cs`, `checks/backgrounds.cs`, `checks/room-04.cs` (the colour of the floor), ArtStyle.md, AssetLog.md, backgrounds.md, player-movement.md
- **Scene or asset changes:** `wall`, `floor`, `platform` and `platform-moving` in `Assets/_Game/Art/Tiles/`. In all five rooms: draw mode Tiled, scale 1, the old size for picture and hit box, walls in front of the floor. `LightLine` and `OutsideWalls` go away. The pot on the moving platform gets its normal scale
- **Covers criteria:** 1, 2, 3, 4, 5, 6
- **Check:** a list of all hit boxes before and after must be the same. The new checks compare the stones on the screen with the picture files, pixel by pixel. Then `backgrounds`, `room-02`, `room-03`, `room-04`, `characters`
- **Not in this task:** doors

### 2. Doors and the paint splash

- **Files:** `ArtSource/tiles.py`, PaintBlob.cs, the new PaintSplash.cs, RoomConfig.cs, `checks/tiles-and-ui.cs`, AssetLog.md, ArtStyle.md, room-clear-door.md
- **Scene or asset changes:** `door-closed` and `door-open` in all five rooms with the same hit boxes. `splash`, the new prefab `PaintSplash`, and its reference in both blob prefabs
- **Covers criteria:** 7, 8, 9, 10, 11
- **Check:** the new checks measure the place and time of the splash, and that nothing splashes when a blob is washed away. Then `core-loop`, `sound`, `boss`, `room-04`
- **Not in this task:** drips, splashes on characters

### 3. The font

- **Files:** `checks/tiles-and-ui.cs`, AssetLog.md, ArtStyle.md, main-menu.md, ending.md
- **Scene or asset changes:** the font and its licence in `Assets/_Game/Art/Fonts/`, the original zip in `ArtSource/`. A TextMesh Pro font without smoothing. All 10 texts get the font, cream, and size 39 or 78. It becomes the standard font, and the old one, LiberationSans, leaves the project, because Unity would put it into every build
- **Covers criteria:** 15, 16
- **Check:** no text has a missing character or runs out of its box, and the letters on the screen have only full pixels. Then `backgrounds`, `core-loop`, `double-enter`
- **Not in this task:** new texts

### 4. HP drops and buttons

- **Files:** `ArtSource/tiles.py`, HealthHud.cs, MenuButton.cs, `checks/tiles-and-ui.cs`, AssetLog.md, ArtStyle.md, health-and-restart.md, main-menu.md, ending.md
- **Scene or asset changes:** `hp-full`, `hp-empty`, `button` and `button-selected` in `Assets/_Game/Art/UI/`. The buttons change their picture instead of their colour. `Square.png` leaves the folder `Placeholders` and stays only as the invisible mask of the wipe on the painting screen
- **Covers criteria:** 12, 13, 14, 17, 18
- **Check:** the new checks read the drops after a hit and a restart, and the buttons with keys and mouse. Then every checks file, and the hit boxes and configs compared with the list from before task 1
- **Not in this task:** the Credits button

## Risks

- **An older checks file looks for the plain pieces that go away.** `backgrounds` looks for `LightLine` and for grey around Room 1. I change these checks together with their spec, and they then measure the bright edge in the picture. `room-04` compares the floor with the old plain grey, and now with its bright edge. I change no tolerance and no time.
- **Thin lines between tiles.** Rooms 2 to 4 and the boss room don't show an art pixel as a whole number of screen pixels, so gaps could appear. The check compares the pixels on the screen. If it finds gaps, I show you before I go on.
- **The hit boxes must not move.** Scale and size change on more than 40 objects. The list from before and after shows every difference.
- **The boss room:** dark stones in front of a nearly black wall. Only their pattern shows where the wall begins. You judge that in Play Mode, and the grey stones are still there as plan B.
- **Saving rooms stores a wrong camera view** because of the Pixel Perfect Camera. I put the right value back before each save and look at the changes.
- **The thin font could be hard to read at size 39.** You judge that on the menu.

## Decisions made while planning

You decided:

| Question | Answer | Why |
|---|---|---|
| Dark or grey stones? | Dark | They stand out in Rooms 1 to 4, and the grey ones nearly disappear in Room 4 |
| Which font? | Not Jam Novel 13 | It looks like an old book and is CC0 |
| Where do splash and drip appear? | Only the splash, where a blob hits the room | Orange-red means danger, and falling drops would look like shots |

These smaller choices are mine, for you to approve:

| Choice | Why |
|---|---|
| Around Room 1 it is near black instead of stones | It looks like that in the mock-up you saw, and the room stands out more |
| All texts are cream, also the ones that are grey today | The style guide gives cream to text, and a thin font needs contrast |
| Three dots instead of "…" | The font doesn't have that character |
| The buttons grow by up to 4 px, and the drops are 1 px closer together | Everything then sits on whole art pixels |
| The old font leaves the project | Otherwise it is in every build and needs its own licence file |
