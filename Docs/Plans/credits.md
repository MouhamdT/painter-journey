# Plan: Credits screen

**Spec:** Docs/Specs/credits.md
**Branch:** task/credits

## What already exists

- The studio, the buttons, the font, the quiet mood of the music, and the draft of the picture `panel`.
- `MenuButton` for the selection and the sounds, and `MenuConfig.startDelay` against a double Enter.
- The asset log with a line for every file.

## Tasks

### 1. The screen and the way there and back

- **Files:** `ArtSource/tiles.py` (`panel`), the new CreditsScreen.cs, MainMenu.cs (`OpenCredits`), the new `checks/credits.cs`, `checks/sound.cs` and `checks/tiles-and-ui.cs` (three buttons, one more scene), CLAUDE.md, main-menu.md, sound.md, tiles-and-ui.md, ArtStyle.md, AssetLog.md
- **Scene or asset changes:** `Credits.unity` with the studio, the panel, the texts, the Back button and the sound prefab (quiet). The Credits button in `MainMenu.unity`. The scene goes to the end of the build list
- **Covers criteria:** 1 to 9
- **Check:** the new `credits` checks, then `backgrounds`, `sound`, `double-enter`, `core-loop`, `tiles-and-ui`

### 2. Clean asset log

- **Files:** AssetLog.md
- **Scene or asset changes:** the unused emoji pictures of TextMesh Pro (EmojiOne) leave the project. Unity would put them into every build, and their licence asks for a credit
- **Check:** a script compares every file in `Assets/_Game/Art` and `Assets/_Game/Audio` with the asset log

## Risks

- **Older checks expect two buttons in the menu.** S from Start now goes to Credits, not to Quit. I change these steps together with the spec, but no tolerance and no time.
- **The text could be too long for the panel.** The check measures it at both screen sizes.

## Decisions made while planning

| Question | Answer | Who |
|---|---|---|
| Which name? | Mouhamd Taweel | You |
| Own scene or a window in the menu? | Own scene, because every screen of the game is one | Claude, for you to approve |
| Remove the unused emoji pictures? | Yes, otherwise they need a credit and are in every build | Claude, for you to approve |
