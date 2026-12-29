# Spec: Sound and music

## Goal

The game gets its sound: one music track, 28 sound effects and two jingles. The dark house feels tense, every action of the player has an answer, and the warnings of the boss can also be heard, so the fights stay hard but fair (Docs/HLD.md). Nothing about the fights changes: every hit box, speed and time stays the same.

## Decisions

| Element | Decision |
|---|---|
| Music | One track, `music-rooms`: "Lonelyhood" by yd from OpenGameArt, CC0, 1:45 long. It is calm and gloomy, without a melody that gets annoying. It loops and never starts from the beginning again when a scene loads |
| Music on the menu, the painting screen, the Ending and the credits | Quiet and muffled, as if it came from another room |
| Music in Rooms 1 to 4 | Normal |
| Music in the boss room | 10 % faster. It also sounds a little higher |
| Sound effects | Made in code from numbers: soft and dark retro sounds, low swishes, wet plops and dull thuds. The jingles use music-box notes |
| Boss warnings | Dash, shots and slam each have their own sound. It starts together with the eye colour |
| Paint pots | They sound only when they shoot, not when they shake |
| Jingles | The music goes quiet for the jingle and comes back where it was |
| Volume setting | None in HA04. The volumes are set once in the config |
| Same sound twice | The same sound plays only once within 0.05 seconds. The two pots of a room always shoot at the same moment, and that must not be twice as loud |
| Repeated sounds | They play at a slightly random pitch, up to 8 % higher or lower |
| Left and right | All sounds come from the middle. The whole room is on screen |

All numbers are in the new config `Assets/_Game/Config/SoundConfig.asset`:

| Field | Value | Meaning |
|---|---|---|
| `music` | `music-rooms.ogg` | The track |
| `musicVolume` | 1 | Music in the rooms and the boss room |
| `quietVolume` | 0.7 | Music on the menu, the painting screen, the Ending and the credits |
| `quietCutoff` | 900 | Hz. Above this the quiet music is muffled |
| `bossSpeed` | 1.1 | Speed of the music in the boss room |
| `moodFade` | 0.5 | Seconds for a change between these three |
| `jingleMusicVolume` | 0.2 | Share of the music's volume during a jingle |
| `jingleFadeDown`, `jingleFadeUp` | 0.1, 0.5 | Seconds before and after a jingle |
| `sameSoundGap` | 0.05 | Seconds in which the same sound plays only once |
| `landMinAirTime` | 0.1 | Seconds in the air before a landing makes a sound |
| `sounds` | list | For each sound: its file, its volume and its random pitch (0.08 or 0) |

The sounds. "Longest" is the time that the game leaves for it:

| Sound | When it plays | Longest | Random pitch |
|---|---|---|---|
| `footstep` | With each bob of the running painter, 5 per second | 0.15 | yes |
| `jump` | The painter leaves the ground with W | 0.25 | yes |
| `land` | The painter lands | 0.2 | yes |
| `brush-swing` | A swing starts | 0.2 | yes |
| `brush-hit` | The brush takes HP from a duck or a pot, and it survives | 0.2 | yes |
| `blob-washed` | The brush washes a blob away | 0.25 | yes |
| `hurt` | The painter loses HP and survives | 0.3 | no |
| `fall` | The painter falls out of the room and survives | 0.5 | no |
| `duck-notices` | The duck starts to chase, once per try | 0.4 | no |
| `duck-jumps` | The duck jumps over the gap | 0.4 | no |
| `duck-dies`, `pot-dies` | The last hit | 0.5 | no |
| `pot-shoots` | A pot fires | 0.3 | yes |
| `blob-splash` | A blob hits the floor, a wall or the ceiling | 0.25 | yes |
| `boss-warns-dash` | The dash warning starts (0.6 s) | 0.55 | no |
| `boss-warns-shots`, `boss-warns-slam` | Their warnings start (0.5 s each) | 0.45 | no |
| `boss-dash` | The dash starts | 0.5 | no |
| `boss-shot` | Each of the three shots, 0.4 s apart | 0.35 | yes |
| `boss-slam` | The boss lands | 0.6 | no |
| `boss-hurt` | The boss loses HP and survives | 0.4 | no |
| `boss-defeated` | The boss reaches 0 HP | 1.2 | no |
| `door-opens` | The door opens | 0.6 | no |
| `light-grows` | Room 4: the light changes because an enemy died | 0.5 | no |
| `painting-wipe` | The new part of the painting is uncovered | 1.5 | no |
| `continue` | Space on the painting screen goes on | 0.4 | no |
| `button-move` | Another button is selected | 0.1 | no |
| `button-press` | A button does something | 0.25 | no |
| `jingle-lose` | The painter reaches 0 HP | 0.9 | no |
| `jingle-win` | The Ending opens with 5 of 5 parts | 3 | no |

## Acceptance criteria

1. When I open the game, music plays on the menu at volume 0.7 and muffled at 900 Hz. When I press Start, it is at 1 and clear within 0.6 seconds, and it goes on from the same place in the track.
2. When I walk from the painting screen into BossRoom, the music is at speed 1.1 within 0.6 seconds. On the Ending it is back at speed 1, quiet and muffled.
3. When the track ends, it starts again without a gap or a click that I can hear.
4. When I run in Room01 for 2 seconds, I hear about 10 footsteps, together with the bobbing. Standing, pushing against a wall and flying through the air make no footsteps.
5. When I press W on the ground, I hear `jump` once, and `land` once when I land. W in the air makes no sound.
6. When I swing at nothing, I hear only `brush-swing`. When the swing hits a duck with 3 HP, I also hear `brush-hit`. On the third hit I hear `duck-dies` instead of `brush-hit`.
7. When a duck touches me at 3 HP, I hear `hurt`. When I fall into the gap at 3 HP, I hear `fall` and not `hurt`.
8. When I reach 0 HP, I hear only `jingle-lose`, and the music goes down to 0.2 of its volume within 0.1 seconds. After the restart the music is back at its normal volume, and its place in the track is later than before the death.
9. When the two pots of Room02 shoot at the same moment, `pot-shoots` plays once. When I wash a blob away I hear `blob-washed`, and when a blob hits a wall I hear `blob-splash`.
10. When I come within 6 units of the duck, I hear `duck-notices` once in that try. In Room02 I hear `duck-jumps` when it jumps over the gap.
11. When the boss warns, I hear a different sound for the dash, the shots and the slam, in the same moment as the eye colour. Each one ends before its attack starts.
12. When the boss dashes, shoots three times and lands, I hear `boss-dash` once, `boss-shot` 3 times and `boss-slam` once. A hit during its blinking makes no `boss-hurt`.
13. When the boss reaches 0 HP, I hear `boss-defeated`, no `boss-hurt` and no `blob-washed`. 0.5 seconds later I hear `door-opens`.
14. When an enemy in Room04 dies and I'm alive, I hear `light-grows` together with its death.
15. When the painting screen opens, `painting-wipe` starts with the wipe after 0.5 seconds. Space after the prompt makes `continue`, and it isn't cut off by the next room. Space during the wipe makes no sound.
16. When the menu opens, no button makes a sound. S, or the mouse on Quit, makes `button-move` once. Enter on Start makes `button-press` once, also when I press it twice quickly.
17. When the Ending opens with 5 of 5 parts, I hear `jingle-win` once and the music goes quiet for it. With 4 parts there is no jingle.
18. When I play the whole game, every hit box, speed and time is the same as before, all older criteria still pass, and there are no errors or warnings in the Console.
19. When I look at the files, every sound is a mono `.wav` with Decompress On Load and ADPCM, the music is an `.ogg` with Streaming and Vorbis, and each file has its line in the asset log.

## Edge cases

- **The duck, a pot or a blob disappears in the moment of its sound:** the sound plays to its end.
- **The room restarts or a scene loads while a sound plays:** the sound plays to its end.
- **Two different sounds at once:** both play. Up to 8 sounds play together. The ninth replaces the oldest one.
- **A fall or a hit that takes the last HP:** only `jingle-lose`.
- **The painter dies, and the pots still shoot during the 1 second before the restart:** they still make their sound.
- **The painter dies less than 0.5 seconds after the last enemy, for example from a blob in the air:** the door still opens, so `door-opens` plays during `jingle-lose`.
- **The painter dies again while the music is still coming back:** it goes down again from where it is.
- **A hit on a blinking boss or on something already dead:** only `brush-swing`.
- **Shaking on a moving platform:** no `land` sound, because it takes at least 0.1 seconds in the air.
- **The painter is put back at the start after a fall:** no `land` sound.
- **An enemy in Room 4 dies while the painter is at 0 HP:** no `light-grows`.
- **A scene is opened on its own in the Editor:** it has the same music and sounds.
- **Unity's sound system restarts, for example because headphones are plugged in:** the music goes on from the same place. A sound that was playing is cut off.
- **Quit:** the game closes at once, so its button sound may be cut off.

## Examples

- Before: the boss rests. I do: wait. After: the dash warning sounds as the eye turns yellow, and 0.6 seconds later it dashes.
- Before: 1 HP in Room03, 40 seconds into the track. I do: touch the duck. After: the jingle, the room restarts, and the music goes on at about 41 seconds.
- Before: the menu with Start selected. I do: press S, then W. After: `button-move` twice.

## Out of scope

- A volume setting, a mute key and a pause menu.
- A second track, or music that changes with each fight in Rooms 1 to 4.
- Sounds for the duck's steps, the moving platforms and a pot's shaking. Voices and background noises of the house.
- Sounds from the left or right, and echoes.
- Any change to the fights, their times or their pictures.
- The credits screen. The asset log gets every line it needs.

## Context for the agent

Read first: `CLAUDE.md`, `Docs/ArtStyle.md` (the asset list, the prompt `music-rooms` and "Sound"), `Docs/Plans/sound.md`.

What this spec changes in older documents:
- `HLD.md`: "calm music between rooms and faster music in fights" becomes one track that is muffled between the rooms, normal in the rooms and faster in the boss room.
- `ArtStyle.md`: three boss warnings instead of one.

Changed on 2026-12-29 while building task 6:
- The track is a free CC0 track and not made in Stable Audio. The agent can't use Stable Audio for me, because its terms don't allow automated use, and the assignment also allows a CC0 track.
- The volumes are 1 and 0.7 instead of 0.5 and 0.35. The track is very quiet, and the ratio between the two stays the same.
