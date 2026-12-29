# Spec: Credits screen

## Goal

The player can see who and what made the game: the student, the AI tools, the music and the font. The credits come from Docs/AssetLog.md, so everything in the game has its origin on the screen or in the log.

## Decisions

| Element | Decision |
|---|---|
| Scene | `Credits.unity`, the last one in the build list |
| Way in | A Credits button in the main menu, between Start and Quit |
| Way back | One Back button, selected when the screen opens. It loads the menu |
| Menu buttons | Same size as today (324 × 84 px), centres 180, 279 and 378 px below the screen centre |
| Look | The studio (`bg-studio`) with a dark panel (`panel`, about 1020 × 760 px) in the middle. The title "Credits" is above it in size 78, the text on it in size 39, all in cream. The Back button (324 × 84 px) is below it |
| Text | See below. It stands still and fits on one screen |
| Double Enter | Presses in the first 0.3 s do nothing, like in the menu (`MenuConfig.startDelay`) |
| Sound | `button-move` and `button-press` as in the menu. The music goes on in the quiet mood |

The text. The bold lines are headings. On the screen they look like the others, because the pixel font has no bold:

> A game by Mouhamd Taweel
>
> **Pictures, made with AI tools**
> The painter and the duck: Retro Diffusion
> The paint pot and the Grey: ChatGPT
> The painting and all backgrounds: Gemini
> Most of them changed or redrawn in code by Claude Code
>
> **Made as code by Claude Code**
> The game code, the small pictures and the frames,
> all sound effects and both jingles
>
> **Music and font**
> "Lonelyhood" by yd, from OpenGameArt (CC0)
> "Not Jam Novel 13" by Not Jam (CC0)

## Acceptance criteria

1. When I open the menu, I see Start, Credits and Quit. Start is yellow.
2. When I press S twice, first Credits is yellow, then Quit. W goes back. The mouse does the same.
3. When I press Enter on Credits, the credits screen opens, and I hear `button-press` once.
4. On the credits screen I see the title, the whole text and the Back button. Nothing overlaps or runs out of the panel, at 1920 × 1080 and at 1280 × 720.
5. When I press Enter or click on Back, the menu opens.
6. When I press Enter twice quickly on Credits, the credits screen stays open.
7. When I go from the menu to the credits and back, the music goes on without a restart.
8. Every tool, pack and font in Docs/AssetLog.md is named on the screen.
9. The older criteria of the menu still pass, and the Console shows no errors or warnings.

## Edge cases

- **Enter twice quickly on Back:** the menu opens and stays. The same with a double click on the top edge of Back, where the Quit button of the menu opens.
- **S or W on the credits screen:** nothing changes, because there is only one button.
- **The mouse rests where the Back button appears:** the screen opens without a sound.
- **The scene is opened on its own in the Editor:** it works the same.

## Examples

- Before: the menu, Start is yellow. I do: S, then Enter. After: the credits screen, and Back is yellow.

## Out of scope

- Scrolling, animation, links and a Credits button on the Ending.

## Context for the agent

Changes in older documents: `main-menu.md` (three buttons), `painting-reveal.md` and `ending.md` (build list), `sound.md` (one more quiet screen), `tiles-and-ui.md` (places of the menu buttons), `CLAUDE.md` (list of scenes), `ArtStyle.md` (`panel` is made).
