# Spec: Last pictures and the font

## Goal

The last placeholders disappear: the plain grey walls, floors, platforms and doors, the HP squares, the grey buttons and the standard font. The whole game then looks like one old, dark house (Docs/HLD.md), and the player always sees where to stand, where the exit is and how much HP is left. Nothing about the fights changes: every hit box, speed and time stays the same.

## Decisions

| Element | Decision |
|---|---|
| Walls, ceilings and floors | Dark old stones: near black with dark grey edges |
| Bright edge | Only what the player can stand on has it: floors and platforms, 4 art pixels (0.125 units) in mid grey. It is part of the picture now, so the extra line `LightLine` goes away |
| Platforms | The same stones, but smaller |
| Moving platforms (Room 3) | Round rollers instead of stones |
| Around Room 1 | Near black. The four plain pieces outside the walls go away |
| Closed door | Dark old boards with two iron bands in a mid grey frame |
| Open door | The same frame, full of warm yellow light |
| Paint splash | When a blob hits the floor, a wall, the ceiling or the door, a splash of 0.5 units shows there for 0.2 seconds. It is only a picture and hurts nobody |
| Paint drip | Not used. Orange-red means danger, and falling drops would look like shots |
| HP display | 3 paint drops, 48 × 48 px, 15 px apart, in the same corner. Full: sky blue. Lost: an empty grey outline |
| Buttons | Dark grey with a grey edge and cream text. Selected: yellow with near-black text |
| Button sizes | Menu 324 × 84 px (before 320 × 80), Ending 300 × 66 px (before 300 × 64), so that one art pixel is exactly 3 screen pixels |
| Font | "Not Jam Novel 13" (CC0) for every text, in cream |
| Text sizes | 78 for the titles and "Part 1 of 5", 39 for everything else. One font pixel is then 6 or 3 screen pixels |
| "The journey continues…" | Written with three dots, because the font has no "…" |
| `panel` | Comes with the credits screen, which is the next feature |

## Values

| Where | Field | Value | Meaning |
|---|---|---|---|
| `RoomConfig` | `splashTime` | 0.2 | Seconds a paint splash is visible |

All other sizes are part of the pictures and the layout.

## Acceptance criteria

**Rooms**

1. When I open any room, every wall, floor, ceiling and platform is made of stones or rollers from our palette. No plain grey area is left.
2. When I look at any floor or platform, its top 0.125 units are mid grey from one end to the other, up to the walls. Walls and ceilings have no such edge.
3. When I run and jump through all rooms, every hit box of walls, floors, platforms, doors and enemies is at the same place and has the same size as before.
4. When I stand on a moving platform in Room03, it carries me as before, its picture moves with it, and the pot on the second platform rides along at its normal size.
5. When I look at a stone picture on the screen, all of its pixels are equally big, and there are no gaps or lines between two tiles.
6. When I am in Room04, the stones and the door are dark outside the light and get brighter with each enemy I defeat, like the wall behind them.

**Doors and paint**

7. When a room starts, the closed door stands in the wall, 1 unit wide and 2 high, and I can't walk through it.
8. When the last enemy dies, after 0.5 seconds the closed door is gone, and I see the open door full of yellow light at the same place. When I touch it, the painting screen loads.
9. When a blob hits the floor, a wall, the ceiling or the door, a splash shows at that place for 0.2 seconds and then disappears.
10. When I wash a blob away, when a blob hits me, or when the boss dies, there is no splash.
11. When I touch a splash, I lose no HP.

**Screens**

12. When a room starts with 3 HP, I see three blue drops in the top left corner. When I lose 1 HP, the right-most blue drop becomes an empty outline. After a restart all three are blue again.
13. When I open the menu, Start is yellow with near-black text, and Quit is dark grey with cream text. When I press S until Quit is selected, they swap (since the credits spec, Credits is between them). The mouse does the same.
14. When I open the Ending, its two buttons look and work the same way.
15. When I look at any text in the game, it is in the new font, with sharp pixels and no missing characters. That includes "A/D move · W jump · Space brush" and "The journey continues...".
16. When I resize the Game view to 1280 × 720, texts and buttons stay centred, and nothing overlaps.

**Whole game**

17. When I play the whole game, all older criteria still pass, and there are no errors or warnings in the Console.
18. When I look at the files, every picture has only palette colours, no half-transparent pixels, and its line in the asset log. The font has its line too. `Square.png` is no longer visible anywhere.

## Edge cases

- **A wall that isn't a whole number of units high** (9.25 and 2.25 in Room03)**:** the last row of stones is cut off. The picture ends exactly with the hit box.
- **A corner where the floor and a wall lie on top of each other:** the wall is in front, so the bright edge ends at the wall.
- **Under the door:** the bright edge of the floor goes on as a doorstep.
- **Two blobs hit the same wall at the same moment:** two splashes.
- **The room restarts while a splash is visible:** it disappears with the room.
- **A splash in the dark Room04:** it is as bright as the blob was.
- **0 HP:** three empty outlines until the room restarts.
- **The mouse rests on one button while the other is selected with the keyboard:** only one button is yellow, as before.
- **A room is opened on its own in the Editor:** it looks the same.

## Examples

- Before: 3 HP in Room01, three blue drops. I do: touch the duck. After: two blue drops, and an empty outline on the right.
- Before: a blob flies to the left wall. I do: jump over it. After: it hits the wall, a splash shows there for 0.2 seconds, and I hear `blob-splash` as before.

## Out of scope

- The credits screen, its button and `panel`. That is the next feature.
- Drips, splashes on the painter or on enemies, particles and animated tiles.
- New stones for each room, and decoration such as grass, chains or lamps.
- Any change to the fights, their times or the shape of the rooms.
- A different place for the HP display, the texts or the buttons, apart from up to 6 px so that they sit on whole pixels.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/ArtStyle.md` (palette, sizes, the "Code" table, the notes about scale and the light line), `Docs/Plans/tiles-and-ui.md`.

What this spec changes in older documents:
- `backgrounds.md`: the light line is part of the pictures, and around Room 1 it is near black instead of grey.
- `health-and-restart.md`: blue drops instead of orange squares, 15 px apart instead of 16.
- `room-clear-door.md`: the look of the closed and the open door.
- `main-menu.md` and `ending.md`: colours, sizes and font of the buttons and texts, and the three dots.
- `painting-reveal.md`: colour, sizes and font of its two texts. `boss.md`: the three dots.
- `ArtStyle.md`: walls are near black with dark grey edges, `drip` is off the list, and the font has a name.
