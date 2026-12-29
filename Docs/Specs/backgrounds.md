# Spec: Backgrounds and the painting with real art

## Goal

The game gets its seven real pictures: four rooms, the great hall, the studio and the painting. The whole game becomes one trip through the painter's abandoned house (Docs/ArtStyle.md). The house stays dark and grey, and the painting is the one colourful thing in it, so every new part feels like a reward (Docs/HLD.md). The fights stay exactly as hard as they are: every hit box, speed and time stays the same.

## Decisions

There are no new gameplay numbers, so no config changes. The painting's timing stays in `PaintingConfig` (`wipeDelay` 0.5, `wipeDuration` 1.5).

| Element | Decision |
|---|---|
| Pictures | The finished files from `ArtSource/`, copied to `Assets/_Game/Art/Backgrounds/`, at 32 pixels per unit |
| Rooms 1 to 4 | `bg-room01` to `bg-room04`, each exactly as big as the inside of its room and behind everything else: 16 × 8 units in Room 1, 22 × 11.5 in the others |
| Boss room | `bg-hall` on the wall. The painting hangs in its frame between the curtains. The old landscape made of squares goes away |
| Menu, painting screen, Ending | `bg-studio` fills the whole screen |
| Room 4 | `bg-room04` replaces the plain `BackWall` and reacts to the light like it. The darkness and the light keep their numbers |
| Light line | A mid grey line (#77767D), 4 art pixels high (0.125 units), on top of every floor and platform, only inside the room. It has no hit box. It moves with the platforms in Room 3. The real platform pictures replace it later |
| Behind the rooms | The camera colour is near black (#1B1A1F) in every scene, so the gap in Room 2 is a dark hole |
| Camera of Room 1 | Size 5.625 instead of 5, so one art pixel is exactly 3 × 3 screen pixels at 1920 × 1080. Everything looks about 11 % smaller. The walls get 1 unit thicker on the outside, only as a picture |
| Cameras of the menu, painting screen and Ending | Size 5.625 instead of 5, for the same reason |
| Rooms 2 to 4 and the boss room | They show the same part of the room as before. All art pixels are equally big (Pixel Perfect Camera, 768 × 432, Stretch Fill), and their edges are a little soft |
| The painting | One picture of 190 × 114 pixels. Its five parts are 38 pixels wide each and touch each other, without lines between them |
| Parts that aren't painted yet | The same picture in grey: a dark grey sky, near-black grass, and everything on it in the greys of the palette |
| Frame | An old carved frame in greys (`painting-frame`), 8 pixels wide, with a square block in each corner |
| Golden frame | The same frame in yellow, cream and orange-red (`painting-frame-gold`). It appears only on the Ending, and only when all 5 parts are painted |
| The colour comes back in the boss room | As before: each hit brings back 1/12 of the colour in the whole painting. Only the painting gets its colour. The hall and the frame stay grey |
| Texts and buttons | They keep their places, words and colours |

Size and place of the painting. At 1920 × 1080 all its pixels are equally big, except in the boss room, where they follow the camera:

| Where | Scale | Painting in units | With the frame | Centre |
|---|---|---|---|---|
| Menu | 1 | 5.94 × 3.56 | 6.44 × 4.06 | (0, 1.1875) |
| Ending | 4/3 | 7.92 × 4.75 | 8.58 × 5.42 | (0, 0.75) |
| Painting screen | 5/3 | 9.90 × 5.94 | 10.73 × 6.77 | (0, 0.4375) |
| Boss room | 2 | 11.88 × 7.13 | 12.88 × 8.13 | (0, 2) |

## Acceptance criteria

1. When I press Play in Room01, Room02, Room03 and Room04 (after its last enemy is dead), I see the entrance hall, the gallery, the stairwell and the cellar. No plain grey wall is left behind the characters, and there is no gap between the picture and the floor, the walls or the ceiling.
2. In every room and in the boss room, when I look at any floor or platform, it has a light line on top, 0.125 high. In Room03 the lines move with the two moving platforms.
3. In Room02, when I look at the gap in the floor, it is near black.
4. In Room01 at 1920 × 1080, the camera shows x −10 to 10 and y −5.625 to 5.625, and there are walls up to the edges of the screen.
5. In Room02, Room03, Room04 and BossRoom, the camera shows x −12 to 12 and y −5 to 8.5, as before, without a black border.
6. When I run through Room02, the pixels of the painter all look equally big, and its outline doesn't flicker.
7. When I press Play in Room04, the room is almost black. A place on the wall 2 units away from the painter has its full brightness, and one 8 units away is almost black. When the last enemy dies, I see the whole cellar.
8. In Room04, when I stand at the right edge of the first ledge, I see the light line of the middle ledge. From the middle ledge I see the line of the high ledge.
9. When I open the menu, I see the studio with the lit lamp, and the whole painting in grey in a carved grey frame. The title, the buttons and the controls line don't touch the painting.
10. When I clear Room01, the painting screen shows the grey painting in the studio. After 0.5 s the colour runs down over the first fifth (the meadow with the sun) in 1.5 s. Then "Part 1 of 5" and "Press Space to continue" appear.
11. After Room02, the first part is already in colour, and the wipe uncovers only the second one (the house). No line is visible between the two parts. It goes on with the tree, the pond and the painter at the easel.
12. When I open the Ending after the whole game, the painting is complete and in full colour, and its frame is golden. With `revealedPart` 1 on `PaintingConfig.asset`, when I open Ending on its own, only the first part is in colour and the frame is grey.
13. When I open BossRoom, I see the hall, and the painting is completely grey. At 6 of 12 HP it has half of its colour, and at 0 HP it has all of it. The curtains, the wall and the frame stay grey.
14. When the player dies in BossRoom, the room restarts after 1 s and the painting is grey again.
15. When I play the game from the menu to the Ending, every hit box, speed and time is the same as before this feature, and the older criteria still pass, apart from the ones this spec changes.
16. During all the checks above, the Console shows no errors or warnings.

## Edge cases

- **Another screen size, for example 1280 × 720:** everything stays in place. The pixels are only perfectly even at 1920 × 1080 and 3840 × 2160.
- **The painting screen or the Ending is opened on its own in the Editor:** as before, `revealedPart` decides which part is shown.
- **The Ending with 4 of 5 parts:** the frame is grey, and the fifth part is grey.
- **A blob, a duck or the Grey in front of the picture:** they are always drawn in front of the wall, the painting and the frame.
- **The light line and the feet:** the characters stand on the same height as before and are drawn in front of the line.
- **The light in Room 4 closes when the painter dies:** the cellar goes dark with it.

## Examples

- Before: Room 2 with a plain grey wall. I do: press Play. After: the gallery with crooked empty frames and a crack that ends above the gap.
- Before: the boss has 6 HP. I do: hit it once. After: the painting has 7/12 of its colour. The curtains are still grey.
- Before: the painting screen after BossRoom. I do: press Space. After: the Ending with the finished painting in a golden frame.

## Out of scope

- Real pictures for floors, walls, platforms, doors, the HP pips and the buttons, and the look of the texts.
- The credits screen and its button. The studio is also its background later.
- An animation of the golden frame, light from the lamp, moving curtains, particles and fades.
- Music and sounds.
- Other hit boxes, places of platforms or enemies, or other times.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/ArtStyle.md` ("For the build steps"), `Docs/Plans/backgrounds.md` and the specs `main-menu`, `painting-reveal`, `ending`, `room-04` and `boss`.

What this spec changes in older specs:
- `main-menu`, `painting-reveal` and `ending`: the background, the size and place of the painting, the grey picture instead of 5 grey panels, and the frame.
- `player-movement`: the camera size of Room 1.
- `room-02`, `room-03`, `room-04`: the placeholder art of parts 2 to 4. `room-04` also: how criteria 3, 5 and 8 are measured, because the wall isn't one plain grey any more.
- `boss`: the painting in a frame instead of a wall-sized landscape, and part 5.
