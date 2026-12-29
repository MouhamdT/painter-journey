# Art Style: The Painter's Journey

**Style version: v1** (2026-12-25)

When the palette, the lines, the view or the mood changes, raise the version here first. The asset log records the version that made each asset.

**The idea:** the Grey took the colour out of the world. The rooms and the enemies are grey. Only the painter and the painting are colourful, so colour always means hope.

## 1. Palette

| Colour | Hex | Job |
|---|---|---|
| Near black | `#1B1A1F` | Darkness, the stones of walls and floors, and the outline of the painter |
| Dark grey | `#3A3A3A` | Enemies, the back walls of the rooms, and the edges of the stones |
| Mid grey | `#77767D` | Platforms, and the outline of the enemies |
| Cream | `#F0DFB8` | Skin, canvas, text, the enemies' flash after a hit, and the Grey's eye before the slam |
| Yellow | `#F2D27A` | Light, the open door, selected buttons, warnings |
| Orange-red | `#E0603A` | Danger: enemy paint, the paint pot's eye, and the painter's flash after a hit |
| Sky blue | `#7EC8E3` | The painter, the brush stroke and HP |
| Green | `#6DBE5A` | Grass and trees |

- Green appears only in the painting and in small stains on the painter. Blue appears only on things that belong to the painter, and in the painting.
- In the painting, all eight colours are free to use. There, orange-red is a roof and apples, not danger.

## 2. Shapes and lines

- Chunky, simple shapes that read at game size.
- The painter has a 1 px near-black outline. The enemies have a 1 px mid grey outline, because a dark outline disappears in the dark rooms.
- Everything that hurts the player has yellow or orange-red on it.

## 3. Size

- **32 pixels per unit** for the whole game. Never scale a sprite in the scene to make it fit. The only exception is the brush stroke and the blobs: code scales them to their hit boxes, by at most 2 %.
- The painter is 32 × 48 px, the duck and the paint pot 32 × 32, the Grey 51 × 77.
- Import settings for sprites: Sprite (2D and UI), Single, 32 pixels per unit, Point (no filter), compression None.
- UI: one art pixel is 3 × 3 px at 1920 × 1080, so an HP drop is 16 × 16 px of art.

- When an original is cut to size, keep its proportions, centre the body and put the feet on the bottom row. Never stretch it.
- Folders: `Assets/_Game/Art/` with `Sprites`, `Backgrounds`, `Tiles` and `UI`, and `Assets/_Game/Audio/` with `SFX` and `Music`. Originals go untouched into `ArtSource/`.
- Sounds: effects are mono `.wav` (Decompress On Load, ADPCM). Music is `.ogg` (Streaming, Vorbis).

## 4. View and light

- Side view at eye level. Light comes from the top left.
- Every character is drawn facing right. Code flips it.

## 5. Mood

Dark, tense, hopeful. The painting is the exception: it is bright and happy.

## 6. Never

- No text inside images. No blur, no smooth gradients.
- No shadow on the ground, no glow painted into a sprite. Light is made in Unity.
- No blue or green on an enemy.
- No colour outside the palette.

## The cast

| In the game | In the code | Story |
|---|---|---|
| The painter | `PlayerController` | Brings the colour back |
| The grey duck | `Chaser` | Fell out of the painting and lost its colour. Yellow eyes |
| The paint pot | `Shooter` | The painter's old pot of worn brushes, with paint running over the rim. One orange-red eye |
| The Grey | `Boss` | Took the colour out of the world. It hides under an old dust sheet, with one eye in the dark hood, and carries a huge worn brush |

Sizes, speeds and attacks stay as the specs say. Only the look changes.

## The rooms

The whole game is one trip through the painter's abandoned house.

| Scene | Place |
|---|---|
| Menu, painting screen, Ending, credits | A warm corner of the studio |
| Room 1 | The entrance hall, with the front door and small, faint stairs |
| Room 2, the gap | The gallery, cracked where the floor is missing |
| Room 3, the tower | The stairwell, with high, narrow windows |
| Room 4, the dark | The cellar, with jars and statues under sheets |
| Boss room | The great hall, with the painting in grey between curtains |

Backgrounds stay darker and simpler than the platforms. Only the floor and the platforms get a bright top edge, so the player always sees where to stand.

## Style block (v1)

> Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

## Tech blocks

**For one object:**

> One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.

**For a scene:**

> One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image.

## Asset list

**Generate** is made in an image or music tool, **code** is made by the agent, and **pack** comes from a free pack.

### Generate: 11 images

| Asset | Size in px | Used in | Tool |
|---|---|---|---|
| `painter` (anchor) | 32 × 48 | Rooms, boss room | Retro Diffusion, RD Lite at 48 × 48 |
| `duck` | 32 × 32 | Rooms 1 to 4 | Retro Diffusion, RD Lite at 32 × 32 |
| `paint-pot` | 32 × 32 | Rooms 1 to 4 | ChatGPT, cut to size in code |
| `grey` | 51 × 77 | Boss room | ChatGPT, cut to size in code |
| `painting` | 190 × 114, scaled in Unity: 1 in the menu, 4/3 in the Ending, 5/3 on the painting screen, 2 in the boss room | Menu, painting screen, Ending, boss room | Gemini |
| `bg-room01` | 512 × 256 | Room 1 | Gemini |
| `bg-room02` | 704 × 368 | Room 2 | Gemini |
| `bg-room03` | 704 × 368 | Room 3 | Gemini |
| `bg-room04` | 704 × 368 | Room 4 | Gemini |
| `bg-hall` | 704 × 368 | Boss room, behind `painting` and its frame | Gemini |
| `bg-studio` | 640 × 360 | Menu, painting screen, Ending, credits | Gemini |

**Cutting to size:** the painting is one picture of 190 × 114, scaled in Unity, and divides into 5 equal parts of 38 pixels. Backgrounds are scaled to their full width, and the extra rows are cut from the top only (32 for Room 1, 28 for the other rooms and the hall). The floor begins at the bottom edge, so never cut there.

**Budget and order:**

1. `painter` first, 4 tries, because every other prompt attaches it.
2. `duck` in Retro Diffusion. On 2026-12-25, one RD Lite image used 7% of the free usage. Then `paint-pot` and `grey` in ChatGPT, 2 to 4 tries each. ChatGPT makes large images that aren't on our pixel grid, so code scales them down, snaps them to the palette and removes the background. If that doesn't look right, go back to RD Lite.
3. The 7 Gemini images, 3 to 4 tries each, so 21 to 28. Start with `painting`. Google doesn't publish the limit. It resets every 5 hours up to a weekly cap, and guides say about 20 images a day, so plan at least two days.

The other numbers are from Lesson 10 (December 2026). Check them in the tool first.

### Code

| File | Size | Used in |
|---|---|---|
| `wall`, `floor` | 32 × 32 px, tiled | Rooms, boss room |
| `platform`, `platform-moving` | 32 × 16 px, tiled | Rooms, Room 3 |
| `door-closed`, `door-open` | 32 × 64 px | Rooms, boss room |
| `painter-grey` | 32 × 48 px | The painter at 0 HP, without colour |
| `brush-stroke` | 48 × 38 px | Player attack |
| `blob`, `blob-boss` | 13 × 13 and 16 × 16 px | Paint pot, the Grey |
| `splash` | 16 × 16 px | Where a blob hits the room |
| `eyes-duck`, `eye-pot` | 32 × 32 px, only the eye pixels of `duck` and `paint-pot` | Room 4, glowing in the dark |
| `grey-brush`, `grey-eye` | 16 × 77 and 6 × 6 px. The eye is white in the file, and code gives it its colour | The Grey |
| `painting-frame`, `painting-frame-gold` | 206 × 130 px, scaled with the painting | Menu, painting screen, Ending, boss room. The golden one only on the finished Ending |
| `painting-grey` | same as `painting` | Unpainted parts, boss room |
| `button`, `button-selected`, `panel` | 9-slice | Menu, Ending, credits |
| `hp-full`, `hp-empty` | 16 × 16 px | HUD |
| Credits screen, and a Credits button in the menu | | Built from the asset log |
| Player sounds | `.wav` | Footstep, jump, land, brush swing, brush hit, blob washed away, hurt, fall |
| Enemy sounds | `.wav` | Duck notices you, duck jumps the gap, duck dies, pot shoots, pot dies, blob splash |
| Boss sounds | `.wav` | Three warnings (dash, shots, slam), dash, slam, shot, hurt, defeated |
| Other sounds | `.wav` | Door opens, light grows (Room 4), painting wipe, continue, button move, button press |
| `jingle-win` | `.wav` | The Ending opens with the finished painting |
| `jingle-lose` | `.wav`, under 1 s | The painter reaches 0 HP |

**Variants made by code:** the grey painting (palette swap), motion and hit flash instead of animation frames, and sounds at a random pitch.

### Pack

| Asset | Licence needed |
|---|---|
| `music-rooms`: "Lonelyhood" by yd, OpenGameArt, 1:45, `.ogg` | CC0 |
| `NotJamNovel13`: "Not Jam Novel 13" by Not Jam, for all text | CC0 |

## Prompts

Paste a prompt as it is. If a result is wrong, don't reword it in the tool: the agent changes one thing here and adds a prompt note.

### `painter` (style v1)

The anchor. Make four and keep the best. If the tool takes a reference image, attach the sketch `ArtSource/reference/painter-sketch.png` (drawn in code, 48 × 48). If it takes a palette, add `ArtSource/reference/palette.hex`.

```text
The hero of the game: a young painter with a sky blue beret and a sky blue smock, a cream apron with small paint stains in orange-red, green and yellow, dark grey trousers and mid grey shoes. Cream skin, short dark grey hair, a simple near-black eye. The painter stands ready and holds a paintbrush upright in the front hand, close to the body, like a sword. The brush has a mid grey handle and a sky blue tip, and the tip is not higher than the beret. Near-black outline. About two thirds as wide as tall, brush included. Drawn as a tiny game sprite, 32 × 48 pixels, with big, visible square pixels, all the same size. The outline is 1 pixel wide, and no other detail is smaller than 2 pixels.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `duck` (style v1)

In RD Lite, attach the sketch `ArtSource/reference/duck-sketch.png`, which was drawn to match the anchor, because RD Lite takes only one reference image. Palette `ArtSource/reference/palette-duck.hex`, size 32 × 32. If the tool takes more pictures, attach the anchor too.

```text
An enemy: a duck that fell out of a painting and lost all its colour. Dark grey body with a few near-black cracks like old dried paint, a mid grey outline and a mid grey beak that is open and angry. Two big, flat, bright yellow eyes with no glow around them. The body faces right and the head is turned a little towards us, so both eyes are visible. It leans forward, ready to run. No blue, no green. As wide as it is tall. In the same style as the attached image. Drawn as a tiny game sprite, 32 × 32 pixels, with big, visible square pixels, all the same size. The outline is 1 pixel wide, and no other detail is smaller than 2 pixels.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `paint-pot` (style v1)

In ChatGPT, attach `ArtSource/reference/style-sheet.png`. It shows the anchor and the finished duck, enlarged.

```text
An enemy: an old round paint pot that came alive. Dark grey metal with a mid grey outline and dents. Three worn, dried-out paintbrushes stick out of the top. Thick orange-red paint runs over the rim and down the left and right sides, but never touches the eye. One big, round, flat orange-red eye in the middle of the pot, with a near-black ring around it, a near-black pupil that looks to the right, and no glow. No blue, no green. As wide as it is tall. In the same style as the attached image, but don't draw the characters from it. Drawn as a tiny game sprite, 32 × 32 pixels, with big, visible square pixels, all the same size. The outline is 1 pixel wide, and no other detail is smaller than 2 pixels.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `grey` (style v1)

In ChatGPT, attach `ArtSource/reference/style-sheet.png`. It shows the anchor and the finished duck, enlarged.

```text
The boss: a tall, heavy figure hidden under an old dust sheet that hangs down to the floor in big folds with a torn edge. The sheet makes a deep hood, and inside the hood there is only empty near-black darkness: no face and no eyes. Old, dried mid grey paint stains on the sheet. Only dark grey and mid grey, with a mid grey outline. Its hands are hidden and it holds nothing. No yellow, orange-red, blue, green or cream. About two thirds as wide as tall. In the same style as the attached image, but don't draw the characters from it. Drawn as a tiny game sprite, 51 × 77 pixels, with big, visible square pixels, all the same size. The outline is 1 pixel wide, and no other detail is smaller than 2 pixels.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `painting` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`, so the painter in part 5 looks the same.

```text
A happy, colourful landscape painting. This picture is the one bright place in a dark game: full daylight, clear strong colours, a light sky, no heavy shadows. For this picture only, the mood is happy and hopeful, not dark or tense. One wide sky blue sky with a few cream clouds and one green meadow run through the whole picture. From left to right, in five equal parts: an open meadow with a yellow sun; a small cream house with an orange-red roof; a big green tree with orange-red apples; a sky blue pond with a cream duck with an orange-red beak; the painter from the attached image, painting at an easel. Each thing stays inside its own fifth of the picture. Leave some extra sky at the top and grass at the bottom. In the same style as the attached image. Drawn as low-resolution pixel art, 320 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No other people, no text, no signature, no border around the image. Wide image, ratio 3:2.
```

### `bg-room01` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`.

```text
The entrance hall of an old, abandoned house, seen straight from the side. On the left third, a closed double front door with an arched window above it. Next to it, a coat stand with one old coat. A few old portraits on the wall with faces too dark to see. An unlit chandelier hangs on a long chain, well below the top. On the right, a small, faint staircase drawn flat against the back wall, almost as dark as the wall. The area around the door is calm and empty. The top eighth of the image is only plain dark wall or ceiling, because it will be cut off. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. Flat view of one back wall, with no perspective and no floor. The wall goes down to the bottom edge of the image, and everything that stands in the room touches that bottom edge. In the same style as the attached image, but don't draw the character from it. Drawn as low-resolution pixel art, 512 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image. Ratio 16:9.
```

### `bg-room02` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`.

```text
A long picture gallery in an old, abandoned house, seen straight from the side. Crooked, empty picture frames of different sizes hang on the wall. About a third of the way from the left, a big crack runs down the wall to the bottom edge. The rest of the wall is plain. The top eighth of the image is only plain dark wall or ceiling, because it will be cut off. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. Flat view of one back wall, with no perspective and no floor. The wall goes down to the bottom edge of the image, and everything that stands in the room touches that bottom edge. In the same style as the attached image, but don't draw the character from it. Drawn as low-resolution pixel art, 704 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image. Ratio 16:9.
```

### `bg-room03` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`.

```text
The inside of a tall, old stairwell in an abandoned house, seen straight from the side. Four high, narrow windows with round tops and weak grey moonlight. Faint old stairs with a thin handrail go up along the back wall, flat against it, almost as dark as the wall. Everything pulls the eye upwards. Nothing else is in the room: the wall is plain and smooth, the window glass is mid grey, and there are no bricks, no columns, no plants, no furniture, no rubble and no beams of light. The top eighth of the image is only plain dark wall or ceiling, because it will be cut off. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. Flat view of one back wall, with no perspective and no floor. The wall goes down to the bottom edge of the image, and everything that stands in the room touches that bottom edge. In the same style as the attached image, but don't draw the character from it. Drawn as low-resolution pixel art, 704 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image. Ratio 16:9.
```

### `bg-room04` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`.

```text
The cellar of an old, abandoned house, seen straight from the side. Low brick arches along the back wall. Shelves with old dusty jars between the arches. Three statues covered with sheets stand on the bottom edge, with only the shape of a head and shoulders under the cloth. The top eighth of the image is only plain dark wall or ceiling, because it will be cut off. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. Flat view of one back wall, with no perspective and no floor. The wall goes down to the bottom edge of the image, and everything that stands in the room touches that bottom edge. In the same style as the attached image, but don't draw the character from it. Drawn as low-resolution pixel art, 704 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image. Ratio 16:9.
```

### `bg-hall` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`.

```text
The great hall of an old, abandoned house, seen straight from the side. The middle of the wall is empty and flat near black, about 70 percent of the image's width and 80 percent of its height, because a painting goes there. Heavy, torn curtains hang open at the far left and the far right. The top eighth of the image is only plain dark wall or ceiling, because it will be cut off. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. Flat view of one back wall, with no perspective and no floor. The wall goes down to the bottom edge of the image, and everything that stands in the room touches that bottom edge. In the same style as the attached image, but don't draw the character from it. Drawn as low-resolution pixel art, 704 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image. Ratio 16:9.
```

### `bg-studio` (style v1)

In Gemini, attach the anchor, enlarged as `ArtSource/reference/painter-large.png`.

```text
A quiet corner of a painter's old studio at night, seen straight from the side. The middle 60 percent of the width is empty, dark wall, because a painting and text go there. In the left fifth, a narrow window with weak moonlight and a canvas covered with a sheet. In the right fifth, a small wooden table with one lit lamp, a few jars and brushes. Use near black, dark grey and mid grey, with yellow and cream only on the lamp and the light around it. In the same style as the attached image, but don't draw the character from it. Drawn as low-resolution pixel art, 640 pixels wide, with visible square pixels, all the same size.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No living people or animals, no text, no signature, no border around the image. Wide image. Ratio 16:9.
```

### `music-rooms` (style v1)

Not used. The game has the CC0 track "Lonelyhood" instead, see the prompt notes.

```text
Instrumental background music for a dark 2D side-view game in an abandoned house. Slow music box melody over a low, soft drone and a quiet, steady pulse. Dark, tense, with a little hope. 80 BPM, minor key, same volume from start to end, no intro, no fade out, no drum fills, no vocals, so it can loop.
```

## Prompt notes

Each note says what drifted and what fixed it.

- **`painter`, hair and trousers (2026-12-25):** the prompt asks for dark grey, but the tool made them mostly mid grey in all four images. The hair was fixed in code. The trousers stay mid grey, because dark grey trousers looked see-through on a dark grey wall in the Unity test.
- **`painter`, reference and palette (2026-12-25):** with the sketch and `palette.hex` attached, all four images had the right size and pose and no colour outside the palette.
- **`duck`, first try (2026-12-25):** RD Core with the sketch gave a messy body with too much detail, a dark outline and orange-red in the eyes and beak. Not used. The next try uses RD Lite, which followed the painter's sketch closely, and a palette without orange-red.
- **`duck`, second try (2026-12-25):** RD Lite with the sketch and `palette-duck.hex` gave a clean duck shape and no orange-red, but the greys were swapped (mid grey body, near black outline), the eyes had no pupils, and there was yellow on the beak and a foot. Fixed in code instead of a new try. In the Unity test the dark body blends into a dark grey wall, but the outline and the eyes keep it easy to see.
- **`paint-pot`, first try (2026-12-25):** ChatGPT got the design right at once: one eye, three brushes and paint over the rim. The large image was taller than wide, so ChatGPT made its own 32 × 32 version with shorter brushes, in our exact colours and with a transparent background. It was better than the version Claude Code shrank from the large image, so that one wasn't used.
- **`grey`, first try (2026-12-25):** ChatGPT followed the prompt and made its own 51 × 77 version, used without any change. In the Unity test it fits the boss's hit box. The empty hood is hard to see on a near-black wall, so check it again with the eye and the painting in place.
- **`painting`, chosen image (2026-12-27):** more than three tries in ChatGPT and four in Gemini, all with the same prompt. The chosen one is from Gemini. Its pixels are even, but it is 192 pixels wide, not 320. The tool added dark green shadows and brown wood, which aren't in the palette, so they become green and orange-red in code. The tree and the pond were wider than their fifth of the picture, so they were redrawn smaller in code. Shrinking alone would have broken the 1 px outline.
- **`bg-room01`, chosen image (2026-12-27):** Gemini followed the prompt: flat wall, only greys, no floor, no person. The image is really 256 × 144 pixels, so exactly 2× gives the planned size. Its wallpaper stripes were too strong behind the characters and are removed in code. The right portrait hung exactly behind the paint pot, so it moved up.
- **`bg-room02`, chosen image (2026-12-27):** Gemini followed the prompt: crooked empty frames, one crack, flat wall, only greys. The image is really 320 × 180 pixels. Scaling that to 704 would give uneven pixels, so it is shown at 2× and the missing wall is added in code instead of cutting rows at the top. All new columns are on the left, so the crack ends above the gap in the floor. Three frames moved, because they touched the paint pots.
- **`bg-room03`, first image (2026-12-27):** Gemini added blue windows, green plants, brown wood, bricks, rubble and beams of light. Tested in Room 3 in colour and in greys only: the duck and the platforms were hard to see, and the bright stairs looked like something to climb. Not used. The prompt now says that nothing else is in the room.
- **`bg-room03`, chosen image (2026-12-29):** with the new sentence Gemini drew only the windows and the stairs on a plain wall. The file was smaller (1408 × 792) and its pixels weren't on an even grid, so the few shapes were redrawn in code. The black area under the stairs looked like real ground, so only thin lines are left. The duck was easier to see on the black, so check it again in motion.
- **`bg-room04`, chosen image (2026-12-29):** Gemini followed the prompt: three covered statues without eyes, flat arches, shelves, only greys. The image is really 256 × 144 pixels and is shown at 2×. Its arches repeat every 87 pixels, so the missing wall could be added without a seam. The new wall has a fourth arch, and the third one is empty, so there are still three statues and the duck stands in front of plain bricks.
- **`bg-hall`, chosen image (2026-12-29):** the curtains and the empty wall are right, but Gemini added a golden candlestick, rubble, a red chair, a plant and coloured sparks. They stood in front of a plain wall, so they were removed in code instead of a new try. The curtains were brighter than the characters and looked like tree trunks, also after a first correction, so they were drawn new in code: tied back, with pleats and a torn hem. In the game they were still as dark grey as the Grey's cloak, so later that day they became near black, with only a few thin pleats, the edge, the cord and the hem in dark grey.
- **`bg-studio`, chosen image (2026-12-29):** Gemini followed the prompt: empty middle, covered canvas and moonlight on the left, lamp on the right. But its pixels were bigger than in the rooms (192 × 108), the window was crooked and the light around the lamp was a hard yellow circle. So the scene was drawn new in code with the same layout, at 320 × 180 pixels shown at 2×, like Rooms 2 to 4 and the hall.
- **`music-rooms` (2026-12-29):** never used. Stable Audio's terms don't allow automated use, and I chose a free CC0 track. The first three suggestions had a clear melody, 24 to 54 clear notes per minute, and I found them annoying. "Lonelyhood" has about 9.
## For the build steps

What the first art step has to change in the game, found by comparing this guide with the scenes and scripts. No hit box may change, so run `/playtest` for every room afterwards.

**Characters and rooms**

- **Characters, stroke and blobs:** done on 2026-12-27, see `Docs/Specs/characters.md`. The scale, the facing, the hit flash, the eyes in Room 4 and the Grey's eye and brush are finished.
- **Scale:** done on 2026-12-29 for floors, walls, platforms and doors. The first three use Draw Mode Tiled at scale 1, with Mesh Type Full Rect, and the hit boxes kept their size. Unity changes the scale of an object when its picture type changes, so set the scale last.
- **Light line:** done on 2026-12-29. The bright edge is part of `floor`, `platform` and `platform-moving`. The old objects `LightLine` and `OutsideWalls` are gone.
- **Doors and splash:** done on 2026-12-29. `door-closed` is on `ClosedBlock` and `door-open` on `Door`, both exactly as big as their hit box. The splash uses the material `Glow` like the blobs, so it is also bright in Room 4. `drip` is off the list: falling orange-red drops would look like shots.
- **HP drops and buttons:** done on 2026-12-29. The canvases use 96 Reference Pixels Per Unit, so one art pixel is 3 screen pixels at 1920 × 1080. The buttons are 9-slice with a border of 4 pixels and swap their picture when they are selected.
- **Panel:** done on 2026-12-29. `panel` is 24 × 24 px, 9-slice with a border of 8 pixels, and lies behind the text of the credits.
- **Font:** done on 2026-12-29. Text sizes are only 39 or 78, so one font pixel is 3 or 6 screen pixels. The font asset is 13 px, without smoothing, and its measurements are rounded to whole pixels, because the font file has 0.99 instead of 1. Every text stands 0.25 off a whole pixel on purpose: an edge exactly between two screen pixels would make letters uneven. "…" isn't in the font: write three dots.
- **`Square.png`:** only the invisible mask of the wipe on the painting screen, in `Art/Sprites/`.
- **Room 4:** done on 2026-12-29. `bg-room04` is on `BackWall` and uses the lit material, so the darkness works on it.
- **Old colours:** Unity multiplies a sprite by its colour, so that colour becomes white. The HUD and the buttons swap sprites instead of colours. The camera background becomes `#1B1A1F`, also so the gap in Room 2 is dark.

**Boss room**

- **Painting:** done on 2026-12-29. The small shader `SpriteColorReturn` mixes `painting-grey` and `painting`, and `ColorReturn` tells it how much. Only the painting gets its colour back. The hall and the frame stay grey.
- **Size of the painting:** `painting-190x114.png` at 2× is 380 × 228 pixels. In the test it fits between the curtains with a frame around it, and all of its pixels are even. The planned 440 × 264 would make them uneven.
- **Size of the painting on the screens:** tested at 1920 × 1080 with camera size 5.625. All pixels are even at 1× on the menu (190 × 114), 4/3× in the Ending (about 253 × 152) and 5/3× on the painting screen (about 317 × 190). These sizes are close to the planned ones. The floor line of `bg-studio` lies between "Part 1 of 5" and "Press Space to continue", so the texts can stay where they are.

**Screens**

- **Cameras:** done on 2026-12-29. The menu, painting screen and Ending have size 5.625, so `bg-studio` fills the screen and one art pixel is exactly 3 × 3 screen pixels. Room 1 has the same size. In the other rooms and the boss room it is 2.5, so they use the Pixel Perfect Camera.
- **Pixel Perfect Camera:** done on 2026-12-29 in Rooms 2 to 4 and the boss room, with 32 pixels per unit, a reference of 768 × 432 and Stretch Fill. The room keeps its size, and all pixels are equally big, with slightly soft edges. Without it, some were 2 and some 3 screen pixels wide. The other screens don't need it: their pixels are exactly 3 × 3.
- **Painting:** done on 2026-12-29 on the menu, the painting screen and the Ending. The sizes are in `Docs/Specs/backgrounds.md`.

**Sound**

- Enemies, blobs and buttons disappear in the same moment as their sound, so a sound never plays from them. One audio object survives scene loads, so the music doesn't restart after every death. The sound spec decides how scenes reach it without a singleton.
- **Music:** done on 2026-12-29. One track with three moods: quiet and muffled on the screens, normal in the rooms, 10 % faster in the boss room. The HLD says the same now.
