# Asset Log: The Painter's Journey

One line for every asset in the game, whoever or whatever made it. The line is written when the asset is made, not at the end of the week. **No line, no asset.**

The prompts are in [ArtStyle.md](ArtStyle.md) under Prompts. A line names the prompt and its style version, for example "`painter`, v1".

## Assets in the game

| File | Tool or source | Prompt and style version | Licence and credit | Changes | Date |
|---|---|---|---|---|---|
| `Assets/_Game/Art/Sprites/painter.png` (original: `ArtSource/painter.png`) | Retro Diffusion, RD Lite, Default style, 48 × 48, background removed, with `painter-sketch.png` and `palette.hex`. The third of four images | `painter`, v1 | Mine under Retro Diffusion's terms, no credit needed | Cleaned up in code by Claude Code: hair dark grey, eye 2 px wide, outline and beret brim closed in near black, stray pixels removed, gap between the legs cleaned. Cut to 32 × 48 with the body in the middle | 2026-12-25 |
| `Assets/_Game/Art/Sprites/duck.png` (original: `ArtSource/duck.png`) | Retro Diffusion, RD Lite, Default style, 32 × 32, background removed, with `duck-sketch.png` and `palette-duck.hex`. The first of two images | `duck`, v1 | Mine under Retro Diffusion's terms, no credit needed | Changed in code by Claude Code: body dark grey with a mid grey outline, shading lines and stray yellow removed, eyes redrawn with pupils and slanted lids, open beak redrawn, legs slimmer. Body shape, wing line and pose are from the original | 2026-12-25 |

## References (not in the game)

These only guided an image tool. They are in `ArtSource/reference/`.

| File | Tool or source | Used for | Date |
|---|---|---|---|
| `painter-sketch.png` | Claude Code, drawn as code | Reference image for `painter` | 2026-12-25 |
| `palette.hex` | Claude Code, from the palette in ArtStyle.md | Palette for Retro Diffusion | 2026-12-25 |
| `anchor-painter.png` | Copy of the finished `painter.png` | Reference image (the anchor) for every other prompt | 2026-12-25 |
| `duck-sketch.png` | Claude Code, drawn as code | Reference image for `duck` | 2026-12-25 |
| `palette-duck.hex`, `palette-enemies.hex` | Claude Code, colours from the palette in ArtStyle.md | Palettes for the enemies in Retro Diffusion | 2026-12-25 |

## Tools and licences

| Tool | What its terms say | Checked |
|---|---|---|
| Retro Diffusion (RD Lite and RD Core) | You own the images if you follow the terms, so they can be published in a game. Images made with free usage are shown in their public gallery, and they may be used to train their models | 2026-12-25, terms updated 2026-12-22 |

## Credits a licence asks for

None yet. Every line here also goes on the credits screen.
