# Plan: the boss, the Grey

**Spec:** Docs/Specs/boss.md
**Branch:** task/boss

## What already exists

- `Room04.unity`: the size, camera, HUD, player and door that BossRoom starts from.
- `Health`: the boss's HP, with the events `Changed` and `Died`. It can't protect anyone after a hit yet. Without that, fast pressing of J would beat the boss in two rests.
- `PaintBlob`: the shots and the splashes, with `Launch` and `Swat`. The brush already washes them away.
- `RoomClear`: opens the door when every enemy in its list is dead. Here the list has one enemy.
- `Chaser`: how an enemy jumps on a curve with a kinematic body, and how it flashes red.
- `RoomConfig.rooms` and the `partArt` lists: a new room needs its name and its part of the painting.
- The house, the tree and the pond in the painting, as shapes to copy for the back wall.

## Tasks

### 1. The boss room and the three attacks

- **Files:** new Enemies/Boss.cs, new Enemies/BossConfig.cs, Health.cs (protection after a hit), checks/boss.cs, the spec health-and-restart
- **Scene or asset changes:** through the Unity CLI: BossConfig.asset, copy Room04 to BossRoom, remove the darkness, the ledges and the enemies, add the boss with its body and eye
- **Covers criteria:** 2 to 10, 12 to 14, 18
- **Check:** `boss`: the time and the place of every attack, each way out with real keys, the damage of each attack, the hits during a rest, the death of the boss and of the player
- **Not in this task:** the color of the back wall

### 2. The color comes back

- **Files:** new Rooms/ColorReturn.cs, checks/boss.cs
- **Scene or asset changes:** the landscape on the back wall of BossRoom, linked to the boss's Health
- **Covers criteria:** 1, 11
- **Check:** `boss`: the color of real pixels at 12, 6 and 0 HP, plus screenshots. The player, the boss and the shots must be easy to see on the wall
- **Not in this task:** color in other rooms

### 3. Into the game, with the finished painting

- **Files:** EndingScreen.cs (the title), RoomConfig.cs (the default list), CLAUDE.md (the scene list), checks/core-loop.cs, the specs main-menu, painting-reveal, room-clear-door, room-04 and ending
- **Scene or asset changes:** BossRoom in the build list after Room04 and in `rooms` on RoomConfig.asset, art for part 5 in PaintingReveal and Ending, the title linked in Ending
- **Covers criteria:** 15, 16, 17, 19, 20
- **Check:** `core-loop` plays the whole game to the finished painting, plus a screenshot of both painting screens
- **Not in this task:** a longer ending, credits or music

All tasks are built in one go. I play the finished boss before I commit it.

## Risks

- **`Health` is shared with the player and all enemies.** Only the boss may use the protection. After task 1, run all older checks again.
- **The boss could be too hard or too easy.** A rest is long enough for 2 hits, so a good fight takes a few rounds of attacks. Every number is in a config, so it is quick to change. I have to try it by hand.
- **The jump over the dash is the tightest moment.** It's worked out on paper: about 0.4 s to press jump when standing still. The check measures it in Play Mode.
- **The landscape could hide the fight.** I look at screenshots in grey, half color and full color.
- **If the boss takes too long,** plan B from the Backlog still works: a stronger Chaser.

## Decisions made while planning

The agent chose the ideas for the boss, as I asked. These are its choices for me to approve.

| Question | Choice | Why |
|---|---|---|
| Who is the boss? | A bigger, colorless copy of the painter | It's the opposite of the painter, who brings the color |
| How do I see its HP? | The painting on the back wall gets its color back | It shows the idea of the game during the fight, and needs no bar |
| How is it fair? | Every attack has its own warning, the order never changes, and only the attacks hurt | The player can learn the fight after a few tries |
| Why three attacks? | One for each skill: jump over, wash away, walk away | It uses everything the player learned in Rooms 1 to 4, with no new controls |
| Why protection while it is red? | One hit per 0.6 s | Otherwise the fight is only about how fast I press J. I first planned 0.4 s, but the review showed that a player who never dodges almost won |
| Why does the dash come after the shots? | Dash, slam, shots | Changed while building: I first planned the slam as the last attack. At half HP, the jump over its splash ended too late to jump over the dash |
| What changes at half HP? | Only shorter rests | More pressure, but nothing new to learn at the end |
| What does part 5 show? | The painter at an easel | The painter finishes the painting and is part of it |
