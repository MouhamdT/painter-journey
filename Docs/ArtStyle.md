# Art Style: The Painter's Journey

**Style version: v1** (2026-12-25)

When the palette, the lines, the view or the mood changes, raise the version here first. The asset log records the version that made each asset.

**The idea:** the Grey took the colour out of the world. The rooms and the enemies are grey. Only the painter and the painting are colourful, so colour always means hope.

## 1. Palette

| Colour | Hex | Job |
|---|---|---|
| Near black | `#1B1A1F` | Darkness, and the outline of the painter |
| Dark grey | `#3A3A3A` | Enemies and walls |
| Mid grey | `#77767D` | Platforms, and the outline of the enemies |
| Cream | `#F0DFB8` | Skin, canvas, text |
| Yellow | `#F2D27A` | Light, the open door, selected buttons, warnings |
| Orange-red | `#E0603A` | Danger: enemy paint and the paint pot's eye |
| Sky blue | `#7EC8E3` | The painter, the brush stroke and HP |
| Green | `#6DBE5A` | Grass and trees |

- Green appears only in the painting and in small stains on the painter. Blue appears only on things that belong to the painter, and in the painting.
- In the painting, all eight colours are free to use. There, orange-red is a roof and apples, not danger.

## 2. Shapes and lines

- Chunky, simple shapes that read at game size.
- The painter has a 1 px near-black outline. The enemies have a 1 px mid grey outline, because a dark outline disappears in the dark rooms.
- Everything that hurts the player has yellow or orange-red on it.

## 3. Size

- **32 pixels per unit** for the whole game. Never scale a sprite in the scene to make it fit.
- The painter is 32 × 48 px, the duck and the paint pot 32 × 32, the Grey 51 × 77.
- Import settings for sprites: Sprite (2D and UI), Single, 32 pixels per unit, Point (no filter), compression None.
- UI: one art pixel is 3 × 3 px at 1920 × 1080, so an HP drop is 16 × 16 px of art.

## 4. View and light

- Side view at eye level. Light comes from the top left.
- Every character is drawn facing right. Code flips it.

## 5. Mood

Dark, tense, hopeful.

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

> One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image.

## Asset list

**Generate** is made in an image or music tool, **code** is made by the agent, and **pack** comes from a free pack.

### Generate: 11 images and 1 track

| Asset | Size in px | Used in | Tool |
|---|---|---|---|
| `painter` (anchor) | 32 × 48 | Rooms, boss room | Retro Diffusion or PixelLab |
| `duck` | 32 × 32 | Rooms 1 to 4 | Retro Diffusion or PixelLab |
| `paint-pot` | 32 × 32 | Rooms 1 to 4 | Retro Diffusion or PixelLab |
| `grey` | 51 × 77 | Boss room | Retro Diffusion or PixelLab |
| `painting` | 320 × 192, and 440 × 264 for the boss room | Menu, painting screen, Ending, boss room | Gemini |
| `bg-room01` | 512 × 256 | Room 1 | Gemini |
| `bg-room02` | 704 × 368 | Room 2 | Gemini |
| `bg-room03` | 704 × 368 | Room 3 | Gemini |
| `bg-room04` | 704 × 368 | Room 4 | Gemini |
| `bg-hall` | 704 × 368 | Boss room, with `painting` inside its frame | Gemini |
| `bg-studio` | 640 × 360 | Menu, painting screen, Ending, credits | Gemini |
| `music-rooms` | loop | Rooms and boss | Stable Audio |

**Budget:** 11 images at 3 to 4 tries each is 33 to 44 generations. Retro Diffusion gives about 10 images once and PixelLab a small trial, so the characters may need Gemini or ChatGPT too. Stable Audio gives about 12 tracks a month. These numbers are from Lesson 10 (December 2026). Check them in the tool first.

### Code

| Group | Assets |
|---|---|
| Room pieces | Wall, floor and ceiling tiles, platform, moving platform, closed door, open door with light |
| Boss parts | The Grey's brush and its eye |
| Effects | Brush stroke, paint blob, splash, hit flash, squash and stretch, enemy drips |
| Painting | The 5 parts cut from `painting`, its grey version, the frame |
| UI | Button (normal and selected), HP drop (full and empty), panel, credits screen |
| Player sounds | Jump, brush swing, brush hit, blob washed away, hurt, fall |
| Enemy sounds | Duck notices you, duck dies, pot shoots, pot dies, blob splash |
| Boss sounds | Warning, dash, slam, shot, hurt |
| Other sounds | Door opens, painting wipe, button move, button press |
| Jingles | Win, lose |

**Variants made by code:** the grey painting (palette swap), motion and hit flash instead of animation frames, and sounds at a random pitch.

### Pack

| Asset | Licence needed |
|---|---|
| One pixel font for all text | CC0 or OFL |

## Prompts

Paste a prompt as it is. If a result is wrong, don't reword it in the tool: the agent changes one thing here and adds a prompt note.

### `painter` (style v1)

The anchor. Make four and keep the best. No reference image yet.

```text
The hero of the game: a young painter with a sky blue beret and a sky blue smock, a cream apron with small paint stains in orange-red, green and yellow, dark grey trousers and mid grey shoes. The painter stands ready and holds a long paintbrush upright in the front hand, like a sword. Near-black outline. About two thirds as wide as tall.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `duck` (style v1)

Attach the anchor.

```text
An enemy: a duck that fell out of a painting and lost all its colour. Dark grey body with a few near-black cracks like old dried paint, a mid grey outline and a mid grey beak that is open and angry. Two big glowing yellow eyes. It leans forward, ready to run. No blue, no green. As wide as it is tall. In the same style as the attached image.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `paint-pot` (style v1)

Attach the anchor.

```text
An enemy: an old round paint pot that came alive. Dark grey metal with a mid grey outline and dents. Three worn, dried-out paintbrushes stick out of the top. Thick orange-red paint runs over the rim and down the front. One big round glowing orange-red eye in the middle of the pot. No blue, no green. As wide as it is tall. In the same style as the attached image.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `grey` (style v1)

Attach the anchor.

```text
The boss: a tall, heavy figure hidden under an old dust sheet that hangs down to the floor in big folds with a torn edge. The sheet makes a deep hood, and inside the hood there is only empty near-black darkness: no face and no eyes. Old, dried mid grey paint stains on the sheet. Only dark grey and mid grey, with a mid grey outline. Its hands are hidden and it holds nothing. No yellow, orange-red, blue, green or cream. About two thirds as wide as tall. In the same style as the attached image.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One object, full body, centred, facing right. Transparent background. No text, no ground, no shadow on the ground, no frame. Square image.
```

### `painting` (style v1)

Attach the anchor, so the painter in part 5 looks the same.

```text
A happy, colourful landscape painting with one wide sky blue sky with a few cream clouds and one green meadow that runs through the whole picture. From left to right, in five equal parts: an open meadow with a yellow sun; a small cream house with an orange-red roof; a big green tree with orange-red apples; a sky blue pond with a cream duck with an orange-red beak; the painter from the attached image, painting at an easel. Each thing stays inside its own fifth of the picture. Ratio 5:3. In the same style as the attached image.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No other people, no text, no signature, no frame. Wide image, ratio 5:3.
```

### `bg-room01` (style v1)

Attach the anchor.

```text
The entrance hall of an old, abandoned house, seen straight from the side. On the left third, a closed double front door with an arched window above it. Next to it, a coat stand with one old coat. A few old portraits on the wall with faces too dark to see. An unlit chandelier hangs from the ceiling. On the right, a small, faint staircase far in the back. The area around the door is calm and empty. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. The bottom edge of the image is where the floor begins, so draw no floor. In the same style as the attached image, but don't draw the character from it.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image. Ratio 16:9.
```

### `bg-room02` (style v1)

Attach the anchor.

```text
A long picture gallery in an old, abandoned house, seen straight from the side. Crooked, empty picture frames of different sizes hang on the wall. About a third of the way from the left, a big crack runs down the wall to the bottom edge, as if the floor below it has broken away. The rest of the wall is plain. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. The bottom edge of the image is where the floor begins, so draw no floor. In the same style as the attached image, but don't draw the character from it.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image. Ratio 16:9.
```

### `bg-room03` (style v1)

Attach the anchor.

```text
The inside of a tall, old stairwell in an abandoned house, seen straight from the side. Four high, narrow windows with round tops and weak grey moonlight. Faint old stairs with a thin handrail go up along the back wall, far away and almost as dark as the wall. Everything pulls the eye upwards. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. The bottom edge of the image is where the floor begins, so draw no floor. In the same style as the attached image, but don't draw the character from it.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image. Ratio 16:9.
```

### `bg-room04` (style v1)

Attach the anchor.

```text
The cellar of an old, abandoned house, seen straight from the side. Low brick arches along the back wall. Shelves with old dusty jars between the arches. Three statues covered with sheets stand near the bottom, and in the dark they could be people. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. The bottom edge of the image is where the floor begins, so draw no floor. In the same style as the attached image, but don't draw the character from it.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image. Ratio 16:9.
```

### `bg-hall` (style v1)

Attach the anchor.

```text
The great hall of an old, abandoned house, seen straight from the side. In the middle hangs one very large, empty picture frame, about two thirds as wide as the image, and the inside of the frame is flat near black. Heavy, torn curtains hang open on the left and right of it. A small unlit chandelier hangs above. The wall behind is plain. Use only near black, dark grey and a little mid grey here, with low contrast, so characters in front of it stay easy to see. The bottom edge of the image is where the floor begins, so draw no floor. In the same style as the attached image, but don't draw the character from it.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image. Ratio 16:9.
```

### `bg-studio` (style v1)

Attach the anchor.

```text
A quiet corner of a painter's old studio at night, seen straight from the side. On the right, a small wooden table with one lit lamp, a few jars and brushes. On the left, a narrow window with weak moonlight and a canvas covered with a sheet. The whole middle of the wall is empty and dark, because a painting and text go there. Use near black, dark grey and mid grey, with yellow and cream only on the lamp and the light around it. In the same style as the attached image, but don't draw the character from it.

Pixel art for a 2D side-view game. Chunky, simple shapes with a clean pixel grid, flat colour areas, no blur and no smooth gradients. Only these eight colours: near black #1B1A1F, dark grey #3A3A3A, mid grey #77767D, cream #F0DFB8, yellow #F2D27A, orange-red #E0603A, sky blue #7EC8E3, green #6DBE5A. Side view at eye level, light from the top left. The mood is dark, tense and hopeful.

One full scene that fills the whole image to the edges. No characters, no text, no signature, no frame. Wide image. Ratio 16:9.
```

## Prompt notes

None yet. Each note says what drifted and which words fixed it.

## For the build steps

- **Hit flash:** the enemies turn red today by tinting the sprite. On a dark grey sprite that tint is almost invisible, so the flash needs a small shader.
- **Boss room wall:** the colour returns today by tinting plain squares. A real picture can't lose its colour that way, so it needs a shader or a grey copy that fades out. Only the painting gets its colour back. The hall around it stays grey.
- **The Grey's eye** changes colour with each attack, so it stays a separate sprite made by code. That's why its prompt asks for an empty hood. The boss spec uses white for the slam. White isn't in the palette, so it becomes cream.
- **The Grey's brush** is a separate sprite made by code, so code can move it without new images: a staff while it rests, behind it for the dash, overhead for the slam, and raised to throw the shots. The brush never hurts the player, only the attacks in the spec do. During the dash it stays behind the body, so it doesn't look like it can hit.
- **The boss spec** still says the Grey looks like the painter. It has to change before the boss is built.
- **Room 4:** the glowing eyes are separate sprites and must sit exactly on the eyes of the new art.
