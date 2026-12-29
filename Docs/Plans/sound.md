# Plan: Sound and music

**Spec:** Docs/Specs/sound.md
**Branch:** task/sound

## What already exists

- No sound at all. Every scene has a camera with an AudioListener, and that is enough.
- `Health` with `Changed` and `Died`. The painter, the duck, the pot and the boss already listen to it for their flash.
- `Boss` has one place where each warning, attack and rest starts. `PaintBlob` has `Swat` and `Disappear`. `RoomClear`, `Door` and `DarkRoom` know when an enemy dies, the door opens and the light changes.
- `PaintingReveal`, `MainMenu`, `EndingScreen` and `MenuButton` for the screens. The first three already ignore a second press.
- The prompt `music-rooms` in ArtStyle.md.
- Play tests for every room, the boss, the characters, the backgrounds and the whole game.

## How it will work

- **`SoundConfig`** is one asset with all numbers and the list of sounds. Each script that makes a sound has it as a field in the Inspector and says, for example, `sounds.Play(Sound.Jump)`.
- **`SoundPlayer`** is one object that plays everything. It survives scene loads, so a sound isn't cut off when an enemy disappears or a scene loads, and the music goes on after a restart.
- **No singleton:** every scene has the same prefab `Sound`. The first one tells the config "I play the sounds" and stays. A later one finds that there is a player already, passes on the mood of its scene (quiet, normal or fast) and removes itself. So every scene also has sound when it is opened on its own.
- **The files** come from one small Python script, `ArtSource/sounds.py`, with a few numbers for each sound. "Shorter" or "lower" changes one number and nothing else.

## Tasks

### 1. The 30 sound files

- **Files:** new ArtSource/sounds.py, AssetLog.md, ArtStyle.md (three boss warnings). Also the small leftovers of the backgrounds review: checks/backgrounds.cs (the cloud check also reads the cut parts), the specs main-menu and ending (the placeholder square)
- **Scene or asset changes:** 28 sounds and 2 jingles in `Assets/_Game/Audio/SFX/`, imported as mono, Decompress On Load, ADPCM
- **Covers criteria:** 19 for the sounds
- **Check:** a script measures the length, loudness and import settings of every file and compares the lengths with the spec. You get one page with a play button for each sound and tell me which ones to change. Then `backgrounds`
- **Not in this task:** sounds in the game

### 2. The sound player and the painter

- **Files:** new Sound.cs, SoundConfig.cs and SoundPlayer.cs in Core, PlayerController.cs, PlayerAttack.cs, new checks/sound.cs, CLAUDE.md (one line under Architecture)
- **Scene or asset changes:** `SoundConfig.asset`, the prefab `Sound` in all 8 scenes with the mood of the scene, and the config on the Player in the 5 rooms
- **Covers criteria:** 4, 5, 7, the swing in 6, and `jingle-lose` in 8
- **Check:** `sound` presses the keys and reads which file plays, when and how often. Then `characters`, `room-02` and `core-loop`
- **Not in this task:** music, enemies

### 3. Ducks, pots, blobs and the rooms

- **Files:** Chaser.cs, Shooter.cs, PaintBlob.cs, Door.cs, DarkRoom.cs, checks/sound.cs
- **Scene or asset changes:** the config on the enemies, the doors, the DarkRoom and the two blob prefabs
- **Covers criteria:** 9, 10, 14, the rest of 6, and the door in 13
- **Check:** `sound`, then `room-02`, `room-03` and `room-04`
- **Not in this task:** the boss

### 4. The boss

- **Files:** Boss.cs, PaintBlob.cs (blobs that vanish with the boss are silent), checks/sound.cs
- **Scene or asset changes:** the config on the Boss
- **Covers criteria:** 11, 12, 13
- **Check:** `sound` compares the start of each warning sound with the eye colour, then `boss`
- **Not in this task:** any change to the attacks or their times

### 5. Menu, painting screen and Ending

- **Files:** MainMenu.cs, MenuButton.cs, PaintingReveal.cs, EndingScreen.cs, checks/sound.cs
- **Scene or asset changes:** the config on these objects
- **Covers criteria:** 15, 16 and `jingle-win` in 17
- **Check:** `sound`, then `double-enter`, `core-loop` and `backgrounds`
- **Not in this task:** the look of the buttons, the credits

### 6. The music

- **Before it:** you choose a track. It became the CC0 track "Lonelyhood" instead of one from Stable Audio
- **Files:** SoundPlayer.cs, SoundConfig.cs (the music numbers of the spec), checks/sound.cs, HLD.md, ArtStyle.md, AssetLog.md
- **Scene or asset changes:** the original in `ArtSource/`. The same file as `Assets/_Game/Audio/Music/music-rooms.ogg`, Streaming and Vorbis. It isn't cut, because it fades out and in by itself. The music gets its own child in the prefab `Sound`, so that the muffling doesn't touch the effects
- **Covers criteria:** 1, 2, 3, 8, 17, 18, 19
- **Check:** `sound` measures the volume, the speed and the place in the track on all screens, after a death and at the end of the loop. Then every checks file, and the hit boxes and configs compared with a list from before task 2. You listen to the whole game
- **Not in this task:** a second track

## Risks

- **I can't hear.** I measure lengths, loudness and times. If a sound is ugly, annoying or too loud, only you can tell. So task 1 ends with you listening, and every volume is one number in the config.
- **The loop of the music.** AI tracks often fade in or out. I look for whole bars and blend the end into the start. If it doesn't work, we need another track, and there are about 12 tries a month.
- **The `.ogg` file.** This Mac has no program that writes it. In task 6 I need a small free one, outside the project, and I ask you before I download it.
- **Older features:** sounds are added in the middle of the player, the enemies and the boss. So every task runs the older checks of the scripts it changes.
- **Double sounds:** a boss that dies also washes away its blobs, a deadly fall is also a hit, and a new menu selects its first button by itself. The spec says what sounds in each case, and `sound` checks it.

## Decisions made while planning

| Question | Answer | Why |
|---|---|---|
| How does the music change? | One track, three moods | Keeps the promise of the HLD with one track to generate |
| What do the effects sound like? | Soft and dark retro | Fits the dark house and the pixel art, and can be made in code |
| How much do sounds warn? | Three boss warnings, pots only when they shoot | You can hear which attack comes, and the rooms stay calm |
| What does the music do during a jingle? | Goes quiet and carries on | Dying often doesn't repeat the same first seconds |
| Can the player turn it off? | Not in HA04 | There is no pause menu, and the assignment doesn't ask for it |

Found while checking the numbers:
- Both pots of a room start their timers together, so they always shoot at the same moment. That is why the same sound plays only once within 0.05 seconds.
- The lose jingle must end before the restart after 1 second, so it is 0.9 seconds long at most.
- The boss warnings last 0.6, 0.5 and 0.5 seconds, so their sounds are a little shorter.
