# Asset Log: The Painter's Journey

One line for every asset in the game, whoever or whatever made it. The line is written when the asset is made, not at the end of the week. **No line, no asset.**

The prompts are in [ArtStyle.md](ArtStyle.md) under Prompts. A line names the prompt and its style version, for example "`painter`, v1".

## Assets in the game

| File | Tool or source | Prompt and style version | Licence and credit | Changes | Date |
|---|---|---|---|---|---|
| `Assets/_Game/Art/Sprites/painter.png` (original: `ArtSource/painter.png`) | Retro Diffusion, RD Lite, Default style, 48 × 48, background removed, with `painter-sketch.png` and `palette.hex`. The third of four images | `painter`, v1 | Mine under Retro Diffusion's terms, no credit needed | Cleaned up in code by Claude Code: hair dark grey, eye 2 px wide, outline and beret brim closed in near black, stray pixels removed, gap between the legs cleaned. Cut to 32 × 48 with the body in the middle | 2026-12-25 |
| `Assets/_Game/Art/Sprites/duck.png` (original: `ArtSource/duck.png`) | Retro Diffusion, RD Lite, Default style, 32 × 32, background removed, with `duck-sketch.png` and `palette-duck.hex`. The first of two images | `duck`, v1 | Mine under Retro Diffusion's terms, no credit needed | Changed in code by Claude Code: body dark grey with a mid grey outline, shading lines and stray yellow removed, eyes redrawn with pupils and slanted lids, open beak redrawn, legs slimmer. Body shape, wing line and pose are from the original | 2026-12-25 |
| `Assets/_Game/Art/Sprites/paint-pot.png` (originals: `ArtSource/paint-pot-large.png`, `ArtSource/paint-pot.png`) | ChatGPT (6.3 Astra), with `style-sheet.png`. It generated the large image and then made the 32 × 32 version from it with its own code | `paint-pot`, v1 | Mine under OpenAI's terms, no credit needed | Moved down by 1 pixel in code by Claude Code, so it stands on the platform. Nothing redrawn | 2026-12-25 |
| `Assets/_Game/Art/Sprites/grey.png` (originals: `ArtSource/grey-large.png`, `ArtSource/grey.png`) | ChatGPT (6.3 Astra), with `style-sheet.png`. It generated the large image and then made the 51 × 77 version from it with its own code | `grey`, v1 | Mine under OpenAI's terms, no credit needed | None | 2026-12-25 |
| `Assets/_Game/Art/Sprites/painter-grey.png` | Claude Code, made in code from `painter.png` | None, a palette swap: sky blue, orange-red and green became dark grey, cream and yellow became mid grey | Mine, same as `painter.png` | None | 2026-12-25 |
| `Assets/_Game/Art/Sprites/eyes-duck.png` | Claude Code, cut out in code from `duck.png` | None | Mine, same as `duck.png` | Only the yellow eye pixels, in the same place | 2026-12-27 |
| `Assets/_Game/Art/Sprites/eye-pot.png` | Claude Code, cut out in code from `paint-pot.png` | None | Mine, same as `paint-pot.png` | Only the orange-red pixels of the eye, in the same place | 2026-12-27 |
| `Assets/_Game/Art/Sprites/brush-stroke.png` | Claude Code, drawn in code (48 × 38) | None | Mine, no licence needed | None | 2026-12-27 |
| `Assets/_Game/Art/Sprites/blob.png` and `blob-boss.png` | Claude Code, drawn in code (13 × 13 and 16 × 16) | None | Mine, no licence needed | None | 2026-12-27 |
| `Assets/_Game/Art/Sprites/grey-brush.png` | Claude Code, drawn in code (16 × 77) | None | Mine, no licence needed | None | 2026-12-27 |
| `Assets/_Game/Art/Sprites/grey-eye.png` | Claude Code, drawn in code (6 × 6) | None | Mine, no licence needed | White in the file. The game gives it the colour of the attack | 2026-12-27 |
| `Assets/_Game/Art/SpriteFlash.shader` and `Flash.mat` | Claude Code, based on Unity's `Sprite-Lit-Default` shader from the Universal Render Pipeline package | None | Unity Companion License, which is for projects made with Unity, like this one | Only the transparency comes from the picture, so the whole shape gets one colour | 2026-12-25 |
| `Assets/_Game/Art/SpriteColorReturn.shader` and `ColorReturn.mat` | Claude Code, based on Unity's `Sprite-Lit-Default` shader from the Universal Render Pipeline package | None | Unity Companion License, which is for projects made with Unity, like this one | Mixes the grey and the coloured painting, so the colour returns in the boss room | 2026-12-29 |
| `Assets/_Game/Art/Backgrounds/painting.png`, `painting-part1.png` to `painting-part5.png`, `painting-grey.png` (original: `ArtSource/painting.jpeg`, cut version: `ArtSource/painting-190x114.png`) | Gemini, with `painter-large.png`. Chosen from four Gemini images and more than three from ChatGPT | `painting`, v1 | Mine under Google's terms, no credit needed | Changed in code by Claude Code: cut to 190 × 114 and to the 8 palette colours, sun and clouds 4 px lower, tree and pond redrawn smaller and all three clouds moved (the one over the house is also narrower), so each one fits its part. The five parts are cut from it, and the grey copy has a grey of the palette for each colour | 2026-12-27 |
| `Assets/_Game/Art/Backgrounds/bg-room01.png` (original: `ArtSource/bg-room01.jpeg`, cut version: `ArtSource/bg-room01-512x256.png`) | Gemini, with `painter-large.png` | `bg-room01`, v1 | Mine under Google's terms, no credit needed | Changed in code by Claude Code: cut to 512 × 256 and to near black, dark grey and mid grey, wallpaper stripes removed, right portrait moved up | 2026-12-27 |
| `Assets/_Game/Art/Backgrounds/bg-room02.png` (original: `ArtSource/bg-room02.jpeg`, cut version: `ArtSource/bg-room02-704x368.png`) | Gemini, with `painter-large.png` | `bg-room02`, v1 | Mine under Google's terms, no credit needed | Changed in code by Claude Code: enlarged to 704 × 368 with more plain wall on the left and at the top, only near black, dark grey and mid grey, two cut-off frames removed, three frames moved, light wall line darkened | 2026-12-27 |
| `Assets/_Game/Art/Backgrounds/bg-room03.png` (original: `ArtSource/bg-room03.jpeg`, redrawn version: `ArtSource/bg-room03-704x368.png`) | Gemini, with `painter-large.png`. The second image, the first one wasn't used | `bg-room03`, v1, with one more sentence | Mine under Google's terms, no credit needed | Redrawn in code by Claude Code at 704 × 368, because its pixels weren't even: same windows and stairs in the same places, only near black, dark grey and mid grey, blue and yellow spots removed, no black area under the stairs | 2026-12-29 |
| `Assets/_Game/Art/Backgrounds/bg-room04.png` (original: `ArtSource/bg-room04.jpeg`, cut version: `ArtSource/bg-room04-704x368.png`) | Gemini, with `painter-large.png` | `bg-room04`, v1 | Mine under Google's terms, no credit needed | Changed in code by Claude Code: enlarged to 704 × 368 by repeating the wall with a fourth arch and more rows of bricks, third arch left empty, only near black, dark grey and mid grey, most light edges on the bricks removed | 2026-12-29 |
| `Assets/_Game/Art/Backgrounds/bg-hall.png` (original: `ArtSource/bg-hall.jpeg`, cut version: `ArtSource/bg-hall-704x368.png`) | Gemini, with `painter-large.png` | `bg-hall`, v1 | Mine under Google's terms, no credit needed | Changed in code by Claude Code: cut to 704 × 368 and to near black, dark grey and mid grey, candlestick, rubble, chair, plant and sparks removed, left side of the wall made from the mirrored right side, both curtains drawn new in code with pleats, a rope and a torn hem | 2026-12-29 |
| `Assets/_Game/Art/Backgrounds/bg-studio.png` (original: `ArtSource/bg-studio.jpeg`, cut version: `ArtSource/bg-studio-640x360.png`) | Gemini, with `painter-large.png` | `bg-studio`, v1 | Mine under Google's terms, no credit needed | Drawn new in code by Claude Code at 640 × 360, with the Gemini image as the model for the layout: window and moonlight, covered canvas, table with lamp, jars and brushes | 2026-12-29 |
| `Assets/_Game/Art/Backgrounds/painting-frame.png` and `painting-frame-gold.png` | Claude Code, drawn in code (206 × 130). I chose the design | None | Mine, no licence needed | The golden one is the same frame in yellow, cream and orange-red | 2026-12-29 |
| `Assets/_Game/Art/Tiles/wall.png`, `floor.png`, `platform.png`, `platform-moving.png` (made by `ArtSource/tiles.py`) | Claude Code, as code: a Python script draws them pixel by pixel | No prompt, code. Chosen from mock-ups, dark stones instead of grey ones | Mine, no licence needed | None | 2026-12-29 |
| `Assets/_Game/Art/Tiles/door-closed.png`, `door-open.png` and `Assets/_Game/Art/Sprites/splash.png` (made by `ArtSource/tiles.py`) | Claude Code, as code: a Python script draws them pixel by pixel | No prompt, code. Chosen from mock-ups | Mine, no licence needed | None | 2026-12-29 |
| `Assets/_Game/Audio/SFX/footstep.wav`, `jump.wav`, `land.wav`, `brush-swing.wav`, `brush-hit.wav`, `blob-washed.wav`, `hurt.wav`, `fall.wav` (made by `ArtSource/sounds.py`) | Claude Code, as code: a Python script turns a few numbers per sound into a file | No prompt, code. Sounds of the painter | Mine, no credit needed | None | 2026-12-29 |
| `Assets/_Game/Audio/SFX/duck-notices.wav`, `duck-jumps.wav`, `duck-dies.wav`, `pot-shoots.wav`, `pot-dies.wav`, `blob-splash.wav` (made by `ArtSource/sounds.py`) | Claude Code, as code: a Python script turns a few numbers per sound into a file | No prompt, code. Sounds of the duck, the paint pot and the blobs | Mine, no credit needed | None | 2026-12-29 |
| `Assets/_Game/Audio/SFX/boss-warns-dash.wav`, `boss-warns-shots.wav`, `boss-warns-slam.wav`, `boss-dash.wav`, `boss-shot.wav`, `boss-slam.wav`, `boss-hurt.wav`, `boss-defeated.wav` (made by `ArtSource/sounds.py`) | Claude Code, as code: a Python script turns a few numbers per sound into a file | No prompt, code. Sounds of the Grey | Mine, no credit needed | None | 2026-12-29 |
| `Assets/_Game/Audio/SFX/door-opens.wav`, `light-grows.wav`, `painting-wipe.wav`, `continue.wav`, `button-move.wav`, `button-press.wav` (made by `ArtSource/sounds.py`) | Claude Code, as code: a Python script turns a few numbers per sound into a file | No prompt, code. Sounds of the house, the painting and the buttons | Mine, no credit needed | None | 2026-12-29 |
| `Assets/_Game/Audio/SFX/jingle-lose.wav`, `jingle-win.wav` (made by `ArtSource/sounds.py`) | Claude Code, as code: a Python script turns a few numbers per sound into a file | No prompt, code. Sounds of the two jingles | Mine, no credit needed | None | 2026-12-29 |
| `Assets/_Game/Audio/Music/music-rooms.ogg` (original: `ArtSource/music-rooms.ogg`) | "Lonelyhood" by yd, from [OpenGameArt](https://opengameart.org/content/lonelyhood). The page also has the project file for the music program LMMS | No prompt, a free track | CC0, no credit needed. I name the musician anyway | None, only renamed | 2026-12-29 |

## References (not in the game)

These only guided an image tool. They are in `ArtSource/reference/`.

| File | Tool or source | Used for | Date |
|---|---|---|---|
| `painter-sketch.png` | Claude Code, drawn as code | Reference image for `painter` | 2026-12-25 |
| `palette.hex` | Claude Code, from the palette in ArtStyle.md | Palette for Retro Diffusion | 2026-12-25 |
| `anchor-painter.png` | Copy of the finished `painter.png` | Reference image (the anchor) for every other prompt | 2026-12-25 |
| `style-sheet.png` | The finished `painter.png` and `duck.png`, enlarged in code | Reference image for `paint-pot` and `grey` in ChatGPT | 2026-12-25 |
| `painter-large.png` | The finished `painter.png`, enlarged in code on white | Reference image for `painting` and the six backgrounds in Gemini | 2026-12-27 |
| `duck-sketch.png` | Claude Code, drawn as code | Reference image for `duck` | 2026-12-25 |
| `palette-duck.hex`, `palette-enemies.hex` | Claude Code, colours from the palette in ArtStyle.md | Palettes for the enemies in Retro Diffusion | 2026-12-25 |

## Tools and licences

| Tool | What its terms say | Checked |
|---|---|---|
| Retro Diffusion (RD Lite and RD Core) | You own the images if you follow the terms, so they can be published in a game. Images made with free usage are shown in their public gallery, and they may be used to train their models | 2026-12-25, terms updated 2026-12-22 |
| ChatGPT (my own workspace) | The workspace owner, which is me, owns the images, and I found no credit rule. Content isn't used for training unless the owner agrees, and the training switch is off. Other users may get similar images, so I don't claim they are unique | 2026-12-25, OpenAI Services Agreement from 2026-01-01 |
| Gemini | Google doesn't claim ownership of the content I generate, and I found no credit rule. I may not claim that a human made it alone, and may not use it to train other AI models | 2026-12-27, Google Terms of Service from 2026-07-30 and Generative AI Prohibited Use Policy |

## Credits a licence asks for

None yet. Every line here also goes on the credits screen.
