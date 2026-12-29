# Dev Log

## 2026-11-11 · Session 1 · Feature backlog with MoSCoW

**Goal:** Get a list of features for my game and sort them with MoSCoW for Backlog.md.

**Model:** Claude Opus 5.5 (claude.ai chat)

**Key prompts:**
> You're a game designer who helps students scope their first game.
>
> I'm making a solo 2D action game in Unity 6.3 LTS this semester. The player is a painter on a journey to complete a painting. The game has 5 rooms: 4 rooms plus a final boss room. Each room has its own obstacles and enemies that the player has to fight. Clearing a room reveals one more part of the painting and opens the next room. I want the player to feel tense but in control, so every fight feels hard but fair. That tension should push the player to keep going, while the painting slowly coming together makes them feel they are building something beautiful.
>
> List 12 candidate features and sort them with MoSCoW (Must, Should, Could, Won't this semester).
>
> Together, the Musts must make a complete game from main menu to ending and nothing more. Keep it to 5 rooms, because I'm one person with one semester.
>
> Reply as a table: Feature | MoSCoW | Why | Effort (S/M/L).
>
> Example row: Clearing a room reveals part of the painting | Must | It is the core reward and progression | M

**What the AI produced:** A table of 12 features: 8 Musts, 2 Shoulds (attack telegraphs and hit feedback, dodge roll), 1 Could (sound and music) and 1 Won't (brush powers).

**Accepted:**
* Two enemy types reused across rooms, to keep the work small
* The boss room and the painting reveal as Musts
* Dodge roll as Should
* Brush powers as Won't

**Changed (and why):**
* Sound and music moved from Could to Must, because HA04 requires AI made music and SFX in the game.
* Main menu and ending screen joined into one row, to keep the table short.
* Shortened all the Why texts so the table is easy to read.

**Rejected (and why):**
* Attack telegraphs and hit feedback, because I don't think it would be cool to have a short cooldown where I can't get hit after an enemy hits me.

**How I verified it:**
I read every row and checked if this is the game I want to work on.

**Time spent:** 45 minutes

## 2026-11-24 · Session 2 · Unity project setup and CLAUDE.md

**Goal:** Set up the Unity 6.3 project inside my HA01 repo and write CLAUDE.md, so the agent knows the rules of my project before it builds anything.

**Model:** Claude Opus 5.5 (claude.ai chat)

**Key prompts:**
> Let's start Home Assignment 02. Here are the assignment PDF and the lecture slides.

> Before we start, give me step by step what I need to install and what you need from me.

> Before you change anything, explain what we are doing now and why.

> Explain in more detail why the UI should listen to events instead of the game code changing the UI directly.

For CLAUDE.md, the AI drafted it from the context-kit template and marked every guess with [?]. Then it asked me about each [?] one at a time and I answered.

**What the AI produced:**
* A setup checklist: Unity 6.3 LTS, Windows Build Support (Mono), the Unity CLI, the Unity plugin for Claude and Git.
* A way to add the Unity project to my existing repo: create it as PainterTemp, then move Assets, Packages and ProjectSettings into painter-journey, because Unity won't create a project in a folder that already exists.
* A first draft of CLAUDE.md with the Unity version, template and input setting checked in the project files, plus [?] for every decision it couldn't know.

**Accepted:**
* Scripts in Assets/_Game/Scripts/<Area>/ with the namespace PainterJourney.<Area>
* All gameplay numbers in ScriptableObject configs in Assets/_Game/Config/
* Health.cs is the only place HP changes, for the player and the enemies
* Game code sends events and the UI listens, game code never touches the UI. I asked for more explanation first: Health.cs announces "HP changed" and the health bar listens, so the UI can change without breaking gameplay and enemies can use Health.cs without having a health bar.
* One scene per screen: MainMenu, Room01, PaintingReveal and Ending
* Controls go through the template's InputSystem_Actions file
* Don't build on the template's SampleScene
* Add the SpriteRenderer before the Collider2D. In the lecturer's Lesson 3 test the collider got size zero and the player fell through the floor. The AI said I could also wait until the agent makes this mistake in my project, but I chose to add it now to prevent the bug.

**Changed (and why):**
* .gitignore: GitHub Desktop only ignored one .vscode file, so it was changed to ignore the whole .vscode folder and .DS_Store. Those are editor and macOS files, not part of the game.
* In Unity Hub I created a local project instead of a Unity Cloud project and picked no source control, because GitHub is already my version control.

**Rejected (and why):**
* The AI first told me to use Unity 6.6.6, mixing up a version from my other class. I rejected it because the HA02 assignment says Unity 6.3 LTS (its mentioned in the docs), I also told it to only use the information I gave it in this chat.

**How I verified it:**
I checked the file list in github desktop, in unity console, after each prompt i check claude.md and verify that it adds the settings right

**Time spent:** 1 hour 25 minutes

## 2026-11-24 · Session 3 · Moving to Claude Code, setup fixes and HA02 plan

**Goal:** Move from the claude.ai chat to Claude Code, so the agent can read the repo and drive the Unity Editor itself. Then get a plan for the HA02 prototype before anything is built.

**Model:** Claude Opus 5.5 (Claude Code desktop app, Plan mode first)

**Key prompts:**
> First task: read the repo, tell me how it's structured and what's in it now, then suggest a plan for the HA02 prototype. Don't change anything until I approve.

> should we do some edits on the task since all the time i ran it on regular chat instead of claude code? then we continue ?

**What the AI produced:**
* A read-only look at the repo, the HA02 PDF and the Lesson 3, 4 and 6 slides. `unity status` showed my project connected and "ready" on 6000.3.29f1.
* Two gaps between CLAUDE.md and the project: Attack wasn't bound to J and there was no Pause action.
* A plan in three parts: setup fixes for working in Claude Code, one spec per feature in build order (player movement, health and restart, brush attack, enemy A, enemy B, room clear and door, painting reveal, main menu, ending), then the Windows build and the GitHub Release.
* Three questions, which I answered: both enemy types in Room01 already, the Ending shows the painting so far (1 of 5), and Pause is only a key binding with no menu.
* The setup fixes, after I approved the plan:
  * .claude/settings.json with the Lesson 3 permission rules: force push, reset --hard and .env are blocked, and git commit and git push always ask me.
  * J added to Attack and a new Pause action on Esc in InputSystem_Actions. Unity reimported it and read the bindings back.
  * Docs/Specs/SPEC-template.md copied from the context-kit.
  * Two CLAUDE.md lines: always use 6000.3.29f1 because 6000.6.6f1 is also installed, and where the spec template is. Plus the HA02 scope and Pause decisions.
  * The Model line of sessions 1 and 2 now says they ran in the claude.ai chat.
* An answer to "how many features im making in the HLD?": 8 Musts in the HLD. HA02 splits its part of them into 9 smaller specs, so each one fits in one build session.

**Accepted:**
* The plan: one spec per feature, in build order, with an interview session that writes the spec and a fresh session that builds it (the Lesson 4 loop)
* The Ending shows the painting so far (1 of 5 parts) in HA02, and the full painting only after the boss later
* Pause as a key binding only, so CLAUDE.md is true, with no pause menu yet
* All the setup fixes listed above
* Adding the permission rules now, so the agent can't commit or push for me

**Changed (and why):**
* Enemies: the AI suggested only one enemy type in Room01 for HA02 and the second one in HA03. I chose both types now to see if it will be too much.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I read every changed file in GitHub Desktop: CLAUDE.md, the Dev Log, the new settings.json and the spec template. I opened InputSystem_Actions in Unity and saw J [Keyboard] under Attack and Escape [Keyboard] under Pause. They don't do anything in Play Mode yet because there is no player script.


**Time spent:** About 45 minutes

## 2026-11-24 · Session 4 · Player movement spec (interview)

**Goal:** Write the spec for the first HA02 feature, player movement, in an interview before anything is built, so a fresh session can build it from the spec alone.

**Model:** Claude Opus 5.5 (Claude Code desktop app, started from the session 3 plan)

**Key prompts:**
> Interview me and write the spec for the first HA02 feature: player movement. Don't write any code or change any scene yet. A later fresh session builds from the spec.

> Ask me one question at a time, with lettered options (a/b/c) where that helps, and your recommendation. Wait for my answer before the next question.

> Every acceptance criterion must be numbered and testable in Play Mode, written as: a starting state, one action, what I see, with numbers.

**What the AI produced:**
* A read of CLAUDE.md, the HLD, the Backlog, the spec template and the input file. It found that the Move action also has W/S, arrow, gamepad and joystick bindings, and that the template camera shows about 17.8 × 10 units, so the room has to fit in that.
* 11 interview questions, each with options and a recommendation: the room layout, player size and start, move speed, jump height, holding vs tapping Space, how short a tap is, air control, A and D together, W/S and the arrows, walls and head bumps, falling out of the room, and coyote time / jump buffer.
* Docs/Specs/player-movement.md from the template: a decisions table with the PlayerConfig values and the Room01 layout, 23 numbered acceptance criteria with numbers and how to measure them in Play Mode, edge cases, examples, out of scope and notes for the build session.

**Accepted:**
* Room01 is a closed 16 × 8 box with one platform 4 wide, 2.5 above the floor, that fits the template camera
* The player is 1 × 1.5, starts on the floor at x = −6 facing right, with a darker marker that shows the facing
* 7 units/s with an instant start and stop, and the same full control in the air
* Jump 3.5 units high with gravity scale 3, about 1 s in the air
* A and D together cancel out, the arrows move too, W/S do nothing and the input file stays the same
* The player stops flat at walls without sticking, and a head bump ends the jump
* A safety net: below y = −10 the player goes back to the start
* No coyote time or jump buffer for now, and both are in Out of scope

**Changed (and why):**
* Jump: the AI recommended a fixed jump height, but I picked a variable height where releasing Space early cuts the jump short, because I want more control in fights. A tap is about 1.5 units and a hold is 3.5 (jumpCutMultiplier 0.65).

**Rejected (and why):**
* The AI first said halving the speed on release gives a 1.5-unit tap. Then it calculated it and corrected itself: halving gives only about 0.9 units, less than the player's own height. So we used 0.65 instead of 0.5.

**How I verified it:**
I read the spec and checked the numbers in the decisions table match my answer.

**Time spent:** 1 hour 30 minutes

## 2026-11-24 · Session 5 · Player movement build

**Goal:** Build the player movement feature from Docs/Specs/player-movement.md in a fresh session, with every scene and asset change made through the Unity CLI against the open Editor.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 plan)

**Key prompts:**
> Build the player movement feature exactly as written in Docs/Specs/player-movement.md. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Make every scene and asset change through the Unity CLI, never by editing .unity, .prefab or .asset files as text.

> Report the files changed, the scene objects and assets created, how each of the 23 acceptance criteria is met, and what I should test in Play Mode.

**What the AI produced:**
* PlayerConfig.cs (a ScriptableObject with the 5 movement numbers) and PlayerController.cs (run, jump, jump cut, ground and wall checks from contact normals, facing marker, fall reset) in Assets/_Game/Scripts/Player/.
* PlayerConfig.asset with the spec values, a 1-unit white placeholder sprite, and a PhysicsMaterial2D with friction 0 for the player.
* Room01.unity from the project's 2D scene template (camera and Global Light 2D), with the floor, walls, ceiling, platform and Player at the spec's positions and sizes. Room01 is the only scene in the build list, and SampleScene is still in the project.
* A Play Mode check with simulated key presses: rest height, full jump, tap, A and D, the wall, the head bump, landing on the platform and the fall reset. The Console stayed at 0 errors and 0 warnings.

**Accepted:**
* The movement feels right: instant run, variable jump, no wall sticking, and all checks pass in Play Mode
* The half-step jump fix, so the jump is really 3.5 units

**Changed (and why):**
* Jump take-off speed: the spec's formula √(2 × g × jumpHeight) only gave a 3.36-unit jump in Unity, because physics runs in 0.02 s steps. That is outside criterion 9's tolerance. The AI added a half-step correction, so the jump is now 3.50 units. jumpHeight still means "how high the feet rise".

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I played Room01 and went through the spec's checklist: moving, jumping, walls, the fall reset and changing Move Speed in PlayerConfig. Everything worked.

**Time spent:** About 15 minutes (build and play-test)

## 2026-11-24 · Session 6 · Health and brush attack specs (interview)

**Goal:** While the player movement build ran, write the next two specs, health-and-restart and brush-attack, in the same interview session, so each build session can start as soon as the feature before it is tested and committed.

**Model:** Claude Opus 5.5 (Claude Code desktop app, the session 4 interview session)

**Key prompts:**
> whle the other chat is working, wanna continue interviewing me for the rest and start a subagent for each afrer we finish the interview

> lets interview for the feature 3 and the rest

**What the AI produced:**
* A change to my plan: the builds run one at a time, not all at once, because each feature builds on the one before and they all edit Room01 in the same Unity Editor.
* 6 questions for health-and-restart and Docs/Specs/health-and-restart.md with 17 acceptance criteria.
* 6 questions for the brush attack and Docs/Specs/brush-attack.md with 20 acceptance criteria.
* The health build session (Session 7), started after I approved its spec.

**Accepted:**
* Health: 3 HP and 1 damage per hit, "Take 1 damage" / "Heal 1" test buttons in the Inspector instead of hazards, 3 orange pips top-left, a 0.15 s red flash, and at 0 HP a dark freeze and a room reload after 1.0 s. Falling out of the room still only resets the player, with no HP lost.
* Brush: a 1.5 × 1.2 hit box for 0.1 s, swinging anywhere with no slowdown, a walk-through test dummy with 3 HP at x = −2, only J attacks (the mouse click and Enter come off Attack), and a blue stroke the size of the hit box.
* Builds one at a time, each after I test and commit the one before.

**Changed (and why):**
* Health: the AI recommended 5 HP, but I picked 3 HP, so every hit matters more.
* Brush: the AI recommended a 0.35 s cooldown, but I picked no cooldown, so every press of J swings. The AI added one rule so the spec has no gap: a press during a running 0.1 s swing is ignored.

**Rejected (and why):**
* Building all the features in parallel, because they would overwrite each other's changes in Room01.

**How I verified it:**
I read both specs and checked that the Decisions tables match my answers before approving them.

**Time spent:** About 35 minutes

## 2026-11-24 · Session 7 · Health and restart build

**Goal:** Build the health-and-restart feature from Docs/Specs/health-and-restart.md in a fresh session: 3 HP, the pips, the red hit flash, the dark death freeze and the room reload. Every scene and asset change goes through the Unity CLI against the open Editor.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 6 spec interview)

**Key prompts:**
> Build the health-and-restart feature exactly as written in Docs/Specs/health-and-restart.md. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Every reference comes from the Inspector: no Find* and no singletons. The game code never references the UI.

> Check in Play Mode (for example by calling TakeDamage and Heal through the CLI) that the pips, the flash, the death freeze and the reload work. Re-check that the 23 movement criteria still hold.

**What the AI produced:**
* Health.cs in Assets/_Game/Scripts/Core/: the only place HP changes, with TakeDamage, Heal, the Changed and Died events and the "Take 1 damage" / "Heal 1" items in the component's ⋮ menu. It has no number field. The player passes PlayerConfig.maxHealth to it in Awake. A small Inspector script (Core/Editor/HealthEditor.cs) shows the current HP read-only in Play Mode.
* Three new PlayerConfig fields with their values on the asset: maxHealth 3, hitFlashDuration 0.15, restartDelay 1.0.
* PlayerController listens to its Health: a 0.15 s red flash on a hit that doesn't kill, and at 0 HP it turns dark, freezes in place (also in mid-air) and ignores input.
* HealthHud.cs (UI) and a HUD canvas in Room01 (Screen Space Overlay, scaled from 1920 × 1080): one 48 × 48 pip per max HP, 16 px apart, 54 px from the top-left corner, orange when full and dark grey when empty.
* RoomRestart.cs (Rooms) on a RoomRestart object in Room01: it reloads the active scene restartDelay seconds after the player dies, only once.
* A Play Mode check through the CLI with a frame-by-frame recorder: hits, heals, the flash timing, death, the reload timing, the mid-air death, maxHealth 5, restartDelay 3, and all 23 movement checks again. The Console stayed at 0 errors and 0 warnings.

**Accepted:**
* The whole feature as the spec describes it: 3 HP, the pips, the red flash, the dark freeze and the reload after 1.0 s
* The small Inspector script that shows the current HP, so I can see the number while testing

**Changed (and why):**
* Nothing this session.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I read the build report. The AI's own Play Mode check through the CLI passed: hits, heals, the flash timing, death, the reload, the mid-air death, changing maxHealth and restartDelay, and all 23 movement checks again, with 0 errors and 0 warnings in the Console. I didn't play-test it myself yet.
On 29 Nov I played it myself from the main menu to the Ending: no errors, everything works, and yes, the health went down when the enemies hit me.

**Time spent:** About 15 minutes

## 2026-11-24 · Session 8 · Brush attack build

**Goal:** Build the brush-attack feature from Docs/Specs/brush-attack.md in a fresh session: J swings the brush, a blue stroke shows exactly the hit box, and a walk-through test dummy with 3 HP gives it something to hit. Every scene and asset change goes through the Unity CLI against the open Editor.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 6 spec interview)

**Key prompts:**
> Build the brush-attack feature exactly as written in Docs/Specs/brush-attack.md. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Remove `<Mouse>/leftButton` and `<Keyboard>/enter` from `Player/Attack` in `Assets/Settings/InputSystem_Actions.inputactions`, through Unity, then read the bindings back.

> Check in Play Mode through the CLI that the 20 acceptance criteria hold, and re-check the movement and health criteria. Leave Room01 open in the Editor and saved.

**What the AI produced:**
* PlayerAttack.cs in Assets/_Game/Scripts/Player/: one swing per press of J, a press during a running swing or during the death pause is ignored, the side is locked at the press, and an OverlapBox each physics step (triggers included) hits each Health at most once per swing and never the player's own.
* A read-only Facing property on PlayerController, and four new PlayerConfig fields under an "Attack" header with their values on the asset: attackWidth 1.5, attackHeight 1.2, attackDuration 0.1, attackDamage 1.
* A BrushStroke child on the Player: the placeholder square in blue (#4A90D9), sorting order 20, sized and placed from PlayerConfig at each swing and shown only during it.
* TestDummy.cs and DummyConfig.cs in a new Assets/_Game/Scripts/Enemies/ folder, DummyConfig.asset (maxHealth 3, hitFlashDuration 0.15), and a grey TestDummy in Room01 at x = −2 with a trigger collider, a 0.15 s red flash and deactivation at 0 HP.
* The left mouse button and Enter bindings removed from Attack through the Input System API. J and the gamepad, touch, joystick and XR bindings stay.
* A Play Mode check through the CLI: all 20 criteria plus three edge cases (a press during a swing, a target walking into the box, J held for 2 s), the movement checks and the health checks again. The Console stayed at 0 errors and 0 warnings.

**Accepted:**
* The whole feature as the spec describes it: J only, a 1.5 × 1.2 box for 0.1 s, 1 damage, no cooldown, the blue stroke and the walk-through dummy with 3 HP

**Changed (and why):**
* The AI's first run showed the blue stroke 0.12 units ahead of the drawn player while running, because the sprite is smoothed between physics steps. The AI moved the stroke into the player's local space, so it now sits on the drawn front edge. The hit box itself was already right.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I checked it myself in Play Mode, and I reviewed the changes in GitHub Desktop before committing. The AI also checked all 20 acceptance criteria itself in Play Mode, driving the keyboard and mouse through the Unity CLI and measuring each result: the stroke's size and position on both sides (1.50 × 1.20, touching the player's front edge), how long it stays on (0.100 s), the dummy's HP after each swing and its 0.15 s red flash, holding J, fast presses, swinging while running at 7 and at the top of a jump, the mouse and Enter doing nothing, running through the dummy, no swing during the death pause, the dummy coming back after the reload, and attackWidth 3 (set back to 1.5 afterwards). It also checked three edge cases (a press during a swing, a target walking into the box, J held for 2 s), re-ran the 23 movement checks and the health checks, and took a Game view screenshot in the middle of a swing. The Console stayed at 0 errors and 0 warnings.

**Time spent:** About 15 minutes (build and the AI's Play Mode check)

## 2026-11-24 · Session 9 · Enemy types and Chaser spec (interview)

**Goal:** Pick the two enemy types for the game and write the spec for enemy type A, while the brush attack build ran.

**Model:** Claude Opus 5.5 (Claude Code desktop app, the session 4 interview session)

**Key prompts:**
> lets interview for the feature 3 and the rest

> btw from now on you test them yourself, i wont test them and fill everything i will only do the commits and check that everything is right

**What the AI produced:**
* A choice of enemy pairs. I picked a Chaser (enemy A, close range) and a Shooter (enemy B, stands on the platform and fires slow paint blobs).
* 7 questions about the Chaser and Docs/Specs/enemy-type-a.md with 18 acceptance criteria.
* A finding while checking the numbers: a jump straight up doesn't dodge the Chaser, because it waits under the player, but a running jump does. Both are written into the criteria and examples.
* A new way of working from now on: the build sessions test every criterion themselves and fill in the whole Dev Log entry, and I review and commit.

**Accepted:**
* Chaser: 1 × 1, 3 HP, 4 units/s (slower than my 7), notices me within 6 units and then chases for good, waits under the platform
* A touch costs 1 HP, then the Chaser pauses for 1.0 s. I'm never invulnerable, which keeps my Session 1 decision
* A brush hit gives a red flash and −1 HP with no knockback, and I can pass through the Chaser
* One Chaser at x = 6, and the test dummy is removed

**Changed (and why):**
* Who tests: from this point the AI's build sessions test the features themselves and fill in the Dev Log, so I can focus on reviewing and committing.

**Rejected (and why):**
* Knockback on the Chaser, because it could be juggled and never reach me, which makes it too easy.
* A solid Chaser, because I could get pinned against a wall.

**How I verified it:**
I read the Chaser spec and checked that the Decisions table matches my answers before approving it.

**Time spent:** About 20 minutes

## 2026-11-24 · Session 10 · Chaser build (enemy type A)

**Goal:** Build enemy type A, the Chaser, from Docs/Specs/enemy-type-a.md in a fresh session, and remove the test dummy. Every scene and asset change goes through the Unity CLI against the open Editor, and the AI tests all 18 criteria itself in Play Mode.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build enemy type A, the Chaser, exactly as written in `Docs/Specs/enemy-type-a.md`. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Remove the test dummy from Room01, and delete `TestDummy.cs`, `DummyConfig.cs` (if separate) and `DummyConfig.asset` through Unity.

> Test all 18 acceptance criteria yourself in Play Mode through the CLI, measuring the results (velocities, HP, timings). Re-check the movement and health criteria and the brush criteria that don't use the dummy.

**What the AI produced:**
* Chaser.cs and ChaserConfig.cs in Assets/_Game/Scripts/Enemies/, and ChaserConfig.asset (maxHealth 3, moveSpeed 4, noticeRange 6, contactDamage 1, hitPause 1.0, hitFlashDuration 0.15). The Chaser waits until the player's x is within noticeRange, then chases for good along the floor by setting linearVelocity.x. On the last step it moves only the distance that is left, so it stops right under the player without shaking. A touch (OnTriggerStay2D) calls the player's Health.TakeDamage and starts the 1.0 s pause. A brush hit gives a 0.15 s red flash, and at 0 HP the object is deactivated.
* A Chaser in Room01 at x = 6, y = −3.5: a 1 × 1 dark purple (#5A4A6A) square, a trigger BoxCollider2D, a Kinematic Rigidbody2D (Interpolate like the player, and Never Sleep so the touch check keeps running while both stand still), its own Health, and the Player reference set in the Inspector.
* The TestDummy object removed from Room01, and TestDummy.cs, DummyConfig.cs and DummyConfig.asset deleted with AssetDatabase.DeleteAsset. One comment in PlayerAttack.cs that named the dummy now names the Chaser.
* A Play Mode check through the CLI with a frame-by-frame driver: all 18 criteria, the spec's edge cases, the movement, health and brush checks again, and a Game view screenshot of the Chaser mid-chase.

**Accepted:**
* The whole feature as the spec describes it: waits until 6 units, chases for good at 4 units/s, waits still under the platform, 1 HP per touch with a 1.0 s pause, a red flash and −1 HP per brush hit with no knockback, walk-through, and gone at 0 HP
* The test dummy removed from the room and the project

**Changed (and why):**
* The AI's first test run measured the pause as 1.02 s instead of 1.0 s, because adding up 50 physics steps of 0.0199999 s left a tiny remainder and cost one extra step. The AI added a small tolerance to the pause timer, and the next run measured exactly 1.00 s between hits.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I checked it myself in Play Mode, and I reviewed the changes in GitHub Desktop before committing. The AI also checked all 18 criteria itself in Play Mode, driving the keyboard through the Unity CLI and measuring each result: the Chaser at (6, −3.5), 1 × 1, #5A4A6A, 3 HP and no dummy; no movement for 5 s with the player at x = −6 and for 3 s at x = −1 (6.01 units away doesn't notice, exactly 6.00 does); Linear Velocity x −4.00 once the player reaches x = 0; −4.00 all the way back to the left wall until it touched the player; standing still under the player on the platform (|dx| 0.0000, velocity 0, no HP lost); touches 3 → 2 → 1 → 0 exactly 1.00 s apart and the reload 1.00 s after death; no second hit when running through it during the pause; a brush hit giving HP 2, a 0.150 s red flash and still −4.00 with no knockback; dead after two more hits, then no damage while walking where it stood; a running jump from 2.00 units away clearing it by 0.28 units and landing on its other side with no damage (a jump straight up lost 1 HP, as the spec says); back at x = 6 with 3 HP after the reload; moveSpeed 2 chasing at −2.00 and noticeRange 10 starting at player x −3.90, each set with Play Mode stopped and set back to 4 and 6 afterwards; only the config and player fields on the Chaser component; the dummy files gone and 0 compile errors. It also checked the spec's edge cases (exactly at noticeRange, a brush hit and a kill during the pause, the fall reset, landing on it, a touch and a brush hit close together), re-ran the 23 movement checks, the health checks and the brush checks that don't use the dummy (with the Chaser switched off for the movement and brush runs, so it couldn't interrupt them), and took a Game view screenshot mid-chase. The Console stayed at 0 errors and 0 warnings.

**Time spent:** About 17 minutes (build and the AI's Play Mode check)

## 2026-11-24 · Session 11 · Shooter, door, painting reveal, main menu and ending specs (interview)

**Goal:** Write the remaining five HA02 specs while the Chaser build ran, so every feature has a spec ready for its build session.

**Model:** Claude Opus 5.5 (Claude Code desktop app, the session 4 interview session)

**Key prompts:**
> ok commited, continue how many features left for this hw ?

**What the AI produced:**
* A status table: 3 features done, 1 building and 5 left to spec and build, then the Windows build.
* Interviews and specs, each approved by me before moving on:
  * Docs/Specs/enemy-type-b.md (the Shooter, 16 acceptance criteria)
  * Docs/Specs/room-clear-door.md (13)
  * Docs/Specs/painting-reveal.md (12)
  * Docs/Specs/main-menu.md (11)
  * Docs/Specs/ending.md (11)
* Two findings while checking the numbers:
  * Blobs must fly through the platform, or almost every shot would hit the platform under the Shooter.
  * The brush can only reach the Shooter from the platform, not from a jump beside it, which corrected something the AI had told me earlier.
* Placeholder PaintingReveal and Ending scenes in the door and painting specs, so each build has a scene to load before the next feature fills it in.

**Accepted:**
* Shooter: on the platform at x = 3, 2 HP, harmless to touch, aimed blobs every 2 s at 5 units/s starting 2 s after the room loads, and the brush swats blobs
* Door: a 1 × 2 door at the bottom of the right wall that glows open 0.5 s after both enemies die, and touching it loads PaintingReveal at once
* Painting reveal: a framed painting of 5 panels, Space to continue to the Ending
* Main menu: the title, a grey painting teaser, Start and Quit (keyboard or mouse) and a controls line
* Ending: "The journey continues…", the painting with part 1 coloured, "1 of 5 parts painted", and Main Menu and Quit

**Changed (and why):**
* Painting reveal: the AI recommended a simple fade, but I picked a brush wipe from top to bottom, because it fits the painter theme. The spec uses a mask so the real HA04 art won't be stretched.

**Rejected (and why):**
* An automatic room end with no door, because the Backlog says the door opens when the room is clear, and walking out feels better.
* A menu without a Quit button, because players would be stuck in the fullscreen Windows build.

**How I verified it:**
I read each spec and checked that its Decisions table matches my answers before approving it.

**Time spent:** About 40 minutes

## 2026-11-24 · Session 12 · Shooter build (enemy type B)

**Goal:** Build enemy type B, the Shooter, from Docs/Specs/enemy-type-b.md in a fresh session. Every scene, prefab and asset change goes through the Unity CLI against the open Editor, and the AI tests all 16 criteria itself in Play Mode.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build enemy type B, the Shooter, exactly as written in `Docs/Specs/enemy-type-b.md`. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Test all 16 acceptance criteria yourself in Play Mode through the CLI, measuring the results (timings, velocities, HP). Re-check the earlier specs' criteria (movement, health, brush, Chaser), switching enemies off where they would interrupt an older check.

**What the AI produced:**
* Shooter.cs, ShooterConfig.cs and PaintBlob.cs in Assets/_Game/Scripts/Enemies/, and ShooterConfig.asset (maxHealth 2, firstShotDelay 2.0, fireInterval 2.0, blobSpeed 5, blobSize 0.4, blobDamage 1, hitFlashDuration 0.15). The Shooter fires its first blob 2.0 s after the room loads, then one every 2.0 s, aimed in a straight line at the player's centre at the moment of firing (straight left if the player stands exactly inside it). The timer counts from the planned time, so the rhythm doesn't drift. A brush hit gives a 0.15 s red flash, and at 0 HP the object is deactivated, so it stops firing.
* Assets/_Game/Prefabs/PaintBlob.prefab, made through the Editor: a 1 × 1 #E0603A square (the Shooter scales it to 0.4 × 0.4), a trigger BoxCollider2D, a Kinematic Rigidbody2D moved by linearVelocity, and PaintBlob. A blob disappears on touching a RoomBounds or the player (found with TryGetComponent<PlayerController>(), then its Health), and flies through everything else.
* RoomBounds.cs in Rooms, an empty marker, on the Floor, WallLeft, WallRight and Ceiling (not on the Platform).
* ISwattable.cs in Core. PaintBlob implements it, and PlayerAttack now calls Swat() on anything swattable in its box, so the Player code doesn't depend on the Enemies code. A blob holds its damage until LateUpdate, so a swing started in the same frame as the touch still swats it first (one of the spec's edge cases).
* One Shooter in Room01 at (3, −1.0): a 1 × 1 #3F5A5A square with a trigger collider, its own Health, and the config, the Player and the blob prefab set in the Inspector.
* A Play Mode check through the CLI with frame-by-frame drivers: all 16 criteria, the spec's edge cases, and the movement, health, brush and Chaser drivers from Session 10 again.

**Accepted:**
* The whole feature as the spec describes it: standing on the platform with 2 HP, blobs at 2, 4, 6 s aimed where the player was, at 5 units/s, 1 HP per blob, through the platform and the enemies, stopped by the floor, the walls and the ceiling, swatted by the brush, harmless to touch, gone at 0 HP, and back after the reload

**Changed (and why):**
* No code changed after the first test run. Two of the AI's checks had to be run again because of the test, not the game: the first "run away" check (C5) only ran the player to x = −2.4, which is still on the blob's line, so the blob hit it. The re-run ran to x = −0.5, and the blob missed. A later run got no keyboard input at all, because the Game view had lost focus. Restarting Play Mode right before each driver fixed that.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I checked it myself in Play Mode, and I reviewed the changes in GitHub Desktop before committing. The AI also tested all 16 acceptance criteria in Play Mode: the first blob after 2 s and then one every 2 s, blobs aimed at the player and flying through the platform, swatting a blob with the brush, two hits from the platform killing the Shooter, the Shooter coming back after a restart, and changing the config values. It also re-ran the checks from the earlier specs, and the Console stayed at 0 errors and 0 warnings.

**Time spent:** About 15 minutes (build and the AI's Play Mode check)

## 2026-11-24 · Session 13 · Room clear and door build

**Goal:** Build the room-clear-and-door feature from Docs/Specs/room-clear-door.md in a fresh session. Every scene and asset change goes through the Unity CLI against the open Editor, and the AI tests all 13 criteria itself in Play Mode.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build the room-clear-and-door feature exactly as written in `Docs/Specs/room-clear-door.md`. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Test all 13 acceptance criteria yourself in Play Mode through the CLI. Re-check the earlier specs' criteria, switching enemies off where they'd interrupt an older check. Make sure the Console is clean.

**What the AI produced:**
* RoomConfig.cs, RoomClear.cs and Door.cs in Assets/_Game/Scripts/Rooms/, and RoomConfig.asset (doorOpenDelay 0.5). RoomClear listens to the Died event of every Health in its Inspector list (the Chaser and the Shooter). When all of them are dead, in any order or in the same frame, it opens the door once, doorOpenDelay seconds later.
* The door in Room01 at x 8 to 9, y −4 to −2: a "Door" object with the yellow glow (#F2D27A), the exit trigger, RoomBounds and Door, and a "ClosedBlock" child with the dark brown-grey block (#4A4038), its solid collider and RoomBounds. Opening turns the block off and the glow and the trigger on. Touching the open doorway (the player found with TryGetComponent<PlayerController>(), ignored while its Health is dead) loads PaintingReveal. Turning the trigger on also catches a player who is already standing in the doorway.
* The right wall shortened to y −2 to 5, a RoomClear object with the Chaser's and the Shooter's Health, the Door and the RoomConfig set in the Inspector.
* Assets/_Game/Scenes/PaintingReveal.unity as a placeholder (only an orthographic camera with a plain #1E1E1E background), and the build list set to Room01, then PaintingReveal.
* A Play Mode check through the CLI with frame-by-frame drivers: all 13 criteria, the spec's edge cases, and the movement, health, brush, Chaser and Shooter drivers from Sessions 10 and 12 again.

**Accepted:**
* The whole feature as the spec describes it: a solid door while any enemy lives, the glow 0.5 s after the last kill, PaintingReveal the moment the living player touches the doorway (also when already pressed against it), blobs stopped at the doorway closed or open, and a closed door with both enemies back after a reload

**Changed (and why):**
* No game code changed after the first test run. One check (the blobs at the door) had to be run again because of the test, not the game: the driver had kept a reference to the blob prefab from an earlier command, which Unity had already thrown away. The re-run took the prefab from the Shooter's own Inspector field, and every blob disappeared at the door.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I checked it myself in Play Mode, and I reviewed the changes in GitHub Desktop before committing. The AI also tested all 13 acceptance criteria in Play Mode: the closed door and the shorter wall, the player stopping at the door, the door staying closed with one enemy left, the glow half a second after the last kill, PaintingReveal loading on touch and when already pressed against the door, the reload closing the door again, blobs stopping at the door, the build list, the delay set to 2 on the config and the Inspector fields. It also re-ran the checks from the earlier specs, and the Console stayed at 0 errors and 0 warnings.

**Time spent:** About 15 minutes (build and the AI's Play Mode check)

## 2026-11-24 · Session 14 · Painting reveal build

**Goal:** Build the painting reveal from Docs/Specs/painting-reveal.md in a fresh session. Every scene and asset change goes through the Unity CLI against the open Editor, and the AI tests all 12 criteria itself in Play Mode.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build the painting reveal exactly as written in `Docs/Specs/painting-reveal.md`. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Test all 12 acceptance criteria yourself in Play Mode through the CLI. Take a Game view screenshot mid-wipe and after it to confirm the look. Re-check that Room01's door still loads PaintingReveal, and the earlier specs' main checks. Make sure the Console is clean.

**What the AI produced:**
* PaintingConfig.cs and PaintingReveal.cs in Assets/_Game/Scripts/UI/, and PaintingConfig.asset (revealedPart 1, totalParts 5, wipeDelay 0.5, wipeDuration 1.5).
* The painting in PaintingReveal, centred at (0, 0.5): a dark brown frame (#5A3E2B) 0.3 thick around five grey panels (#6A6A6A), and over panel 1 the placeholder landscape (sky blue #7EC8E3 on top, grass green #6DBE5A below) set to "Visible Inside Mask". A SpriteMask under a pivot at the panel's top edge grows down at an even speed, so only the mask is scaled and the art is never stretched.
* "Part 1 of 5" (white) and "Press Space to continue" (light grey, smaller) in TextMeshPro on a uGUI canvas under the painting. The TMP Essential Resources were imported, because the project didn't have them yet.
* The script hides the text, waits wipeDelay, runs the wipe over wipeDuration, then shows both lines in the same frame. From the next frame on, a new press of the Jump action (the same InputActionReference the player uses) loads Ending, once.
* Assets/_Game/Scenes/Ending.unity as a placeholder (only a camera with the plain #1E1E1E background), and the build list set to Room01, PaintingReveal, Ending.
* A Play Mode check through the CLI with frame-by-frame drivers: all 12 criteria, the spec's edge cases, two Game view screenshots, and the movement, health, brush, Chaser, Shooter and door drivers from Sessions 10, 12 and 13 again.

**Accepted:**
* The whole feature as the spec describes it: the grey framed painting with no text at the start, the colour brushed down panel 1 from 0.5 s to 2.0 s, the two lines appearing together, Space ignored during the wipe and while held from before the prompt, and the Ending loading on a new press
* A thin strip of frame colour between neighbouring panels (each panel is drawn 1.9 wide in its 2-wide slot), because five touching panels of the same flat grey would look like one grey block

**Changed (and why):**
* The first test run showed the reveal script with no config and no input action. The setup had assigned them and then opened another scene before saving, which threw the references away. The AI assigned them again with the scene open, and the next run passed. No game code changed after that.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I played the reveal myself: I watched the colour brush down the first panel, tried pressing Space too early, and continued to the Ending. I also went through the diff in GitHub Desktop before committing. On top of that, the AI ran all 12 acceptance criteria in Play Mode (including a full run from Room01 through the door and a longer wipe set in the config) and re-checked the earlier features, with no errors or warnings in the Console.

**Time spent:** About 15 minutes (build and the AI's Play Mode check)

## 2026-11-24 · Session 15 · Main menu build

**Goal:** Build the main menu from Docs/Specs/main-menu.md in a fresh session. Every scene and asset change goes through the Unity CLI against the open Editor, and the AI tests all 11 criteria itself in Play Mode.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build the main menu exactly as written in `Docs/Specs/main-menu.md`. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Test all 11 acceptance criteria yourself in Play Mode through the CLI, including keyboard navigation, mouse hover and click, and Quit stopping Play Mode. Take a Game view screenshot to confirm the layout at 1920 × 1080 and at 1280 × 720. Check a full run from MainMenu through Room01, the door and the reveal to the Ending. Make sure the Console is clean.

**What the AI produced:**
* MainMenu.cs in Assets/_Game/Scripts/UI/ with StartGame (loads Room01) and QuitGame (stops Play Mode in the Editor, Application.Quit in the build), hooked to the buttons' OnClick in the Inspector. A second press before the scene changes is ignored, so Enter twice loads Room01 once.
* MenuButton.cs in the same folder: hovering a button selects it, and the label turns dark while the button is selected and white otherwise. The Button's own colour tint gives the yellow (#F2D27A) for the selected state and grey (#6A6A6A) otherwise, so only one button is yellow at a time.
* Assets/_Game/Scenes/MainMenu.unity: a camera with the dark #1E1E1E background; the small painting at (0, 1.2) (a dark brown frame 0.15 thick around five grey panels, with the same thin frame strip between panels as in PaintingReveal); a Screen Space Overlay canvas scaled from 1920 × 1080 with the title, the Start and Quit buttons and the controls line in TextMeshPro; a MainMenu object; and an EventSystem with the Input System UI Input Module using the project's UI action map, Start as the first selected object, and background clicks not clearing the selection. The buttons only navigate up and down, so A and D do nothing.
* The build list set to MainMenu, Room01, PaintingReveal, Ending.
* A Play Mode check through the CLI with frame-by-frame drivers: all 11 criteria, the spec's edge cases, screenshots at both sizes, both ways of quitting, a full run to the Ending, and the movement, health, brush, Chaser, Shooter and door drivers from the earlier sessions again.

**Accepted:**
* The whole feature as the spec describes it: the title, the grey teaser painting, Start selected and yellow on opening, W/S and the arrows moving the selection, Enter and a click on Start loading a fresh Room01, hover selecting a button, Quit stopping Play Mode, A/D/Space/J/Esc ignored, and the layout holding at 1280 × 720
* MenuButton.cs as a small extra script, because the Button's colour tint only changes the background, and the spec wants dark text on the yellow button and hover to move the selection

**Changed (and why):**
* No game code changed after the first test run. Two of the AI's test commands had to be run again because of the shell, not the game: the helper that sets the Game view size and the loop over the two Quit tests passed their arguments as one word, so they never ran. Run one by one, both passed.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I tried the menu myself in Play Mode and looked through the changes in GitHub Desktop before committing. The AI drove every acceptance criterion and edge case with simulated keys and mouse input, looked at screenshots at two screen sizes, played through from the menu to the Ending and re-ran the drivers for the older features. Leaving out the screenshot capture, which adds two warnings of its own on the Mac, the Console stayed empty.

**Time spent:** 35 minutes.

## 2026-11-24 · Session 16 · Ending build

**Goal:** Build the Ending from Docs/Specs/ending.md in a fresh session. Every scene change goes through the Unity CLI against the open Editor, and the AI tests all 11 criteria itself in Play Mode.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build the Ending exactly as written in `Docs/Specs/ending.md`. The spec is the source of truth. Don't add anything that isn't in it, and list ideas as suggestions at the end instead.

> Test all 11 acceptance criteria yourself in Play Mode through the CLI, including a full run: MainMenu → Start → Room01 (kill both enemies) → door → reveal → Space → Ending → Main Menu → Start again. Take a Game view screenshot at 1920 × 1080 and at 1280 × 720. Re-run the earlier features' checks. Make sure the Console is clean.

**What the AI produced:**
* EndingScreen.cs in Assets/_Game/Scripts/UI/: on opening it writes "N of M parts painted" from PaintingConfig (revealedPart and totalParts). MainMenu loads the MainMenu scene and QuitGame works like the menu's Quit, both hooked to the buttons' OnClick in the Inspector, and a second press before the scene changes is ignored.
* Assets/_Game/Scenes/Ending.unity filled in: the dark camera, the framed painting at (0, 0.8) (8 × 4.8 panel area, dark brown frame 0.25 thick, five grey panels with panel 1 showing the sky and grass), a Screen Space Overlay canvas scaled from 1920 × 1080 with "The journey continues…", the progress text and the Main Menu and Quit buttons (the main menu's colour tint and MenuButton script, up/down navigation only), an EndingScreen object, and an EventSystem with the Input System UI Input Module and Main Menu selected first.
* A Play Mode check through the CLI with frame-by-frame drivers: all 11 criteria, the spec's edge cases, screenshots at both sizes, two full runs from the menu, and the drivers for all earlier features.

**Accepted:**
* The whole feature as the spec describes it: the coloured first panel and four grey ones, "1 of 5 parts painted", Main Menu yellow on opening, W/S and the arrows moving the selection, Enter and a click returning to the menu, Quit stopping Play Mode, A/D/Space/J/Esc ignored, a held Space or Enter from the reveal not pressing anything, the text following revealedPart, and the layout holding at 1280 × 720
* The same thin frame strip between panels as in PaintingReveal and MainMenu (each panel drawn slightly narrower than its 1.6 slot)

**Changed (and why):**
* No game code changed after the first test run. Three earlier-feature drivers had to be run again because of the test setup, not the game: the brush and Chaser drivers lost keyboard input halfway when the Game view lost focus, and the reveal driver was started with a wrong file name. Re-run with the Game view focused, all three passed.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
I opened the Ending in Play Mode myself and read through the diff before committing. The AI pressed through every criterion and edge case with simulated keyboard and mouse input, compared the layout at two screen sizes, played the game from the menu to the Ending and back twice, and repeated the older features' drivers. Not counting the two warnings the Mac screenshot capture adds, nothing appeared in the Console.

**Time spent:** About 35 minutes (build and the AI's Play Mode check)

## 2026-11-24 · Session 17 · Windows build

**Goal:** Make a Windows 64-bit build of the HA02 prototype for the GitHub Release, through the Unity CLI against the open Editor, without changing any Player Settings.

**Model:** Claude Opus 5.5 (Claude Code desktop app, a side session started from the session 4 interview session)

**Key prompts:**
> Build for Windows 64-bit (StandaloneWindows64) with exactly the scenes in the build list, into `Builds/Windows/`. Name the executable after the current product name. Don't change any Player Settings.

> Check the build result: success, no errors in the build report, and the output folder containing the `.exe`, the `_Data` folder and `UnityPlayer.dll`. Make sure the Editor is back on the Mac target afterwards and that the Console is clean.

**What the AI produced:**
* A Windows 64-bit Mono build in Builds/Windows/ (ignored by git): The Painter's Journey.exe, The Painter's Journey_Data with the four scenes (MainMenu, Room01, PaintingReveal, Ending), UnityPlayer.dll and Unity's support files, about 100 MB in total.
* A read-out of the current Player Settings (company DefaultCompany, product PainterTemp, 1920 × 1080, Fullscreen Window, Mono) with a suggestion to rename the product.

**Accepted:**
* The build as it came out: it succeeded with no errors, and the only warnings came from URP's ray tracing shaders, which this 2D game doesn't use and Windows doesn't compile
* Unity's own updates to the URP settings, the Default Volume Profile and ProjectSettings during the build (shader stripping data, missing defaults filled in), committed so they don't come back on every build

**Changed (and why):**
* After the build the Editor stayed on the Windows target, so the AI switched it back to macOS to keep Play Mode as it was. The switch reloaded the open scene and left two font warnings in the Console. They didn't come back after the scene was reopened and the scripts recompiled.
* The product name was renamed from the setup leftover "PainterTemp" to "The Painter's Journey" before the release, and the build was made again so the exe and its data folder carry the new name.

**Rejected (and why):**
* Changing the company name (still DefaultCompany). Players don't see it in the window title or the file names, so it stays for now.

**How I verified it:**
The AI made the build itself and checked the build report and the files in the output folder; the game couldn't be started on the Mac, because the build is a Windows program. I went through the changed files in GitHub Desktop before committing.
On 1 Dec my friend downloaded the zip from the GitHub Release and ran the build on their Windows PC while I watched. We played from the main menu through the room, the painting and the Ending: everything worked, with no crashes or errors.

**Time spent:** About 20 minutes (two builds, checks and Dev Log)

## 2026-12-13 · Session 18 · Agentic workflow (HA03 setup)

**Goal:** Set up a fixed workflow for HA03, so every feature is planned, implemented, reviewed and merged through a pull request.

**Model:** Claude Opus 5.5 (Claude Code desktop app), plus a second agent for the review

**Key prompts (summarised):**
* Read the lecture slides and work out what HA03 needs.
* Set up the workflow from the HA03 brief: a skill for each step, and CLAUDE.md explaining how they fit together.
* Should HA03 go in a new repo? I already submitted the HA02 link, and new commits would change the latest commit date.
* Explain the whole workflow with an example from my game before we continue.

**What the AI produced:**
* Four skills, one per step: plan-feature, implement-feature, review-feature and open-pr.
* A fifth skill, playtest, which plays the game with simulated keys and measures the results. Its first test goes from the main menu to the Ending.
* Three hook scripts: one blocks text edits to scenes, prefabs and assets, one compiles after every C# edit, and one runs the tests before the agent finishes. They are not switched on yet.
* A Workflow section in CLAUDE.md, and the scope updated from HA02 to HA03.

**Accepted:**
* Staying in the same repo, with a branch and a pull request for each feature. The HA02 commits keep their original dates.
* Four separate steps, each in a new session. I approve the plan, every commit and every merge.
* playtest as my custom skill, because in HA02 the test code was written again in almost every build session.

**Changed (and why):**
* The first playtest failed on the brush attack. The test was wrong, not the game: the player stopped too far away for the Chaser to notice. The test was corrected.
* The review agent found six problems and they were all fixed. The most important one was a hook that could report errors that were already fixed.

**Rejected (and why):**
* A new repo for HA03, because the workflow has to live in the project's own repo and its history is part of the work.

**How I verified it:**
I read the Workflow section in CLAUDE.md in the pull request and explained the four steps in my own words. The AI ran the full playtest, which passed with an empty Console, and tried each hook script with working and broken code. The workflow hasn't been used on a real feature yet. Room 2 will be the first.

**Time spent:** About 30 minutes

## 2026-12-13 · Session 19 · Fix: double Enter on the Ending (HA03)

**Goal:** Pressing Enter twice quickly on the Ending opened the main menu and then started Room01. The menu should open and wait for a new press. The review then found the same problem with the mouse: a double click on Main Menu closed the game.

**Model:** Claude Opus 5.5 (Claude Code desktop app)

**Key prompts (summarised):**
* Fix the double Enter bug with /implement-feature: first a check that fails, then the fix.
* Use a pause of 0.3 s, stored in a new config asset.
* Let the core loop check wait 0.5 s before its first Enter.
* Fix two review findings: the double click that closes the game, and the checks that repeated the same press speed.

**What the AI produced:**
* A new playtest check, double-enter. It failed at all three press speeds before the fix.
* A change in MainMenu.cs: Start ignores presses for the first 0.3 s after the menu opens.
* MenuConfig.cs and MenuConfig.asset for that number, linked in the MainMenu scene.
* The pause added to the main menu and Ending specs.
* After the review: Quit has the same 0.3 s pause as Start, with a double-click check that failed before this fix.

**Accepted:**
* The short pause. The second press reached the menu as a normal new press, so only time can tell the two apart.
* The config asset, because CLAUDE.md keeps tuning numbers out of the scripts.

**Changed (and why):**
* The core loop check failed after the fix. It pressed Enter about 0.13 s after the menu opened, inside the new pause. The game was right, so only the check's first wait was changed.
* The first version of the double-enter check listed five press speeds, but the three fastest all measured about 0.17 s, the time the menu takes to load. Only one of them was kept.

**Rejected (and why):**
* A constant in MainMenu.cs, because the number belongs in a config.
* Using the pause only when the menu opens from the Ending, because it needs extra code to pass that between scenes.

**How I verified it:**
I went through the code changes and tried the fix myself in Play Mode: a fast double Enter on the Ending now stays on the menu. After the review fixes I tried the double click too, and the menu stayed open. The AI ran the new check in Play Mode before and after the fix: double presses at different speeds, then a normal press that still starts the game. It also played the full loop from the menu to the Ending. Both passed at the end with an empty Console. After the review fixes, the AI ran both again with the new double-click check, and checked that Quit still works after the pause. Everything passed.

**Time spent:** About 20 minutes

## 2026-12-13 · Session 20 · Room 2, the gap (HA03)

**Goal:** Build Room 2 as the first full feature with the new workflow: plan, implement, review, pull request. The room has a gap in the floor and paints part 2 of the painting.

**Model:** Claude Opus 5.5 (Claude Code desktop app)

**Key prompts (summarised):**
* Plan Room 2 with a gap in the floor, one Chaser and two Shooters. A fall costs 1 HP.
* After playing it: let the Chaser jump over the gap to reach me, and slow down the shots.
* After playing it again: the enemies are too close together, so make the room bigger.
* Connect the rooms, and add something new to part 2 of the painting.
* Use subagents for the separate steps, so I don't have to open a new chat each time.

**What the AI produced:**
* A spec and a plan for Room 2, built in six tasks with a commit after each one or two.
* The Room02 scene, fall damage, and a Chaser that waits 0.4 s at the edge and then jumps across.
* RunProgress, which remembers the last cleared room, and a list of rooms in RoomConfig.
* A small house in part 2 of the painting.
* A playtest for Room 2 (35 checks), and a core loop check that now plays both rooms (25 checks).
* A review by a separate subagent. It found no bugs in the game code, but outdated lines in the older specs and some cases without a saved check. Both were fixed.

**Accepted:**
* Starting every room with full health, because each room starts fresh.
* One painting screen for all rooms. It shows the part of the room that was just cleared.

**Changed (and why):**
* The Chaser first stopped at the edge and waited. I changed it to jump, because waiting was too passive.
* The shots went from 5 to 3.5 units per second, because the Chaser got harder.
* The room went from 16 to 22 units wide. The two Shooters and the Chaser were in one tight corner.
* The jump code first broke Room 1, where there is no gap. The core loop check found it, and it was fixed before the commit.
* The HLD now says the rooms look scary and the painter is colorful, and /open-pr no longer adds checkboxes.
* CLAUDE.md said every step needs a new session. Now only the review does, because that is how I really work.

**Rejected (and why):**
* A Chaser that also jumps onto platforms. There would be no safe place left.
* A camera that follows the player. Shots could come from outside the screen.

**How I verified it:**
I played Room 2 after the tasks and asked for changes when something felt wrong: the Chaser, the shot speed and the size of the room. The AI ran the Room 2 checks, the full game from the menu to the Ending, and the older double Enter check in Play Mode. All of them passed with an empty Console. The Windows build hasn't been tested with Room 2.

**Time spent:** About 1 hour

## 2026-12-13 · Session 21 · Room 3, the tower (HA03)

**Goal:** Build Room 3. The door is at the top, and the only way up is over two moving platforms. It paints part 3 of the painting.

**Model:** Claude Opus 5.5 (Claude Code desktop app)

**Key prompts (summarised):**
* Make the rest of the rooms. Choose creative ideas that fit the concept of the game, and stop after each room so I can test, review and commit.
* Approve the plan for the Tower.

**What the AI produced:**
* The idea, a spec and a plan, which I approved before the build.
* The Room03 scene and MovingPlatform.cs, with the speed and the waiting time in RoomConfig.
* A change in PlayerController.cs, so the player moves with a platform.
* A tree in part 3 of the painting.
* A playtest for Room 3 (34 checks), and a core loop check that plays all three rooms (30 checks).
* A review by a separate subagent. It found no bugs that must be fixed. The spec said that a fall never costs health, but landing on a living Chaser does. The spec now says so, and the missing checks were added.

**Accepted:**
* A fall costs no health in this room, because climbing again is enough.
* One Shooter that rides on a platform. It needed no new code.

**Changed (and why):**
* The upper levels are 0.25 to 0.75 lower than in the plan. In the first build the player hit the ceiling, and the last jump was too short. The playtest found it.
* The /plan-feature skill now says that building can run in the same session, like CLAUDE.md.

**Rejected (and why):**
* Platforms that move up and down, because one coming down could squeeze the player.
* A jump that loses the platform's speed. A jump straight up would miss the platform.

**How I verified it:**
I played Room 3 and the whole game myself before the commit. The climb and the shots felt good, so I changed nothing. The AI ran the Room 3 checks in Play Mode, including the whole climb with real key presses, then the full game and the older Room 2 and double Enter checks. All of them passed with an empty Console. The Windows build hasn't been tested with Room 3.

**Time spent:** About 30 minutes

## 2026-12-13 · Session 22 · Room 4, the dark (HA03)

**Goal:** Build Room 4, the last room before the boss. It's almost black, and the light around the painter grows with every enemy that dies. It paints part 4 of the painting.

**Model:** Claude Opus 5.5 (Claude Code desktop app)

**Key prompts (summarised):**
* Continue with the next room, with ideas that fit the concept of the game (from Session 21).
* Approve the plan for the dark room.

**What the AI produced:**
* A quick test of the darkness in Play Mode before the plan, then a spec and a plan, which I approved.
* The Room04 scene, DarkRoom.cs, and DarkRoomConfig with all the numbers of the light.
* An event in RoomClear.cs that tells how many enemies are dead.
* A material that glows in the dark, for the enemies' eyes and the shots.
* A pond with a duck in part 4 of the painting.
* A playtest for Room 4 (31 checks) that also measures the brightness of real pixels, and a core loop check that plays all four rooms (35 checks).

**Accepted:**
* The last kill lights up the whole room. It shows the idea of the game: the painter brings the light back.
* Everything that can hurt the player glows, so the dark stays fair.

**Changed (and why):**
* The distance where the light has full brightness became a number in the config. The plan had it only as a text.
* The grey background is a sprite in this room. In the other rooms it's the camera's background color, which ignores light.

**Rejected (and why):**
* A gap in the floor, because a hole that you can't see would be unfair.
* Two Chasers, because they could cost 2 HP at once.

**How I verified it:**
The AI ran the Room 4 checks, the full game and the older checks for Rooms 2 and 3 and the double Enter in Play Mode. All of them passed with an empty Console. A separate AI review found no bugs. It found three things that no check covered, so the AI added those checks, and they passed too. The Windows build hasn't been tested with Room 4.

**Time spent:** About 55 minutes

## 2026-12-13 · Session 23 · The boss, the Grey (HA03)

**Goal:** Build the boss, the last part of HA03. It took the color out of the world, and every hit brings some of it back. Beating it finishes the painting.

**Model:** Claude Opus 5.5 (Claude Code desktop app)

**Key prompts (summarised):**
* Continue with the boss, with ideas that fit the concept of the game (from Session 21).
* Approve the plan for the boss.

**What the AI produced:**
* A spec and a plan, which I approved. The AI calculated first if every attack can be dodged.
* The BossRoom scene, Boss.cs with three attacks (dash, slam and shots), and BossConfig with all the numbers.
* ColorReturn.cs, which gives the painting on the back wall its color back while the boss loses HP.
* A short protection in Health.cs, which only the boss uses after a hit.
* Part 5 of the painting (the painter at an easel) and a new title on the Ending when the painting is finished.
* A playtest for the boss (40 checks). At the end, a simple robot player fights the whole boss with only the keys. The core loop check now plays the whole game (41 checks).

**Accepted:**
* The boss has no health bar. The color of the wall shows its HP.
* Only the attacks hurt, and each one has its own warning, so the fight is hard but fair.

**Changed (and why):**
* The order of the attacks. The plan had the slam last, right before the dash. The robot player always got hit there: after the jump over the splash it landed too late to jump over the dash. Now the order is dash, slam, shots, and the spec was changed first.
* After the review: the corner behind the boss was a safe place from the dash, so now the boss turns around and dashes into the room.
* After the review: standing next to the boss could cost all 3 HP in one attack, so now it stops shooting after a hit.
* After the review: a player who only pressed J almost won, so the protection after a hit is 0.6 s and not 0.4 s.

**Rejected (and why):**
* Random attacks, because the player couldn't learn the fight.
* A boss that can be hit without a pause, because then the fight is only about pressing J fast.

**How I verified it:**
The AI ran the boss checks, the whole game and the older checks for Rooms 2 to 4 and the double Enter in Play Mode. All of them passed with an empty Console. The robot player won in 49 seconds with all 3 HP. A separate AI review found no serious bugs, but three problems with the fairness (see Changed). For each one, the AI first wrote a check that failed, then fixed it. The Windows build hasn't been tested with the boss.

**Time spent:** About 1.5 hours

## 2026-12-13 · Session 24 · New keys for jump and attack (HA03)

**Goal:** Jump with W and attack with Space.

**Model:** Claude Opus 5.5 (Claude Code desktop app)

**Key prompts (summarised):**
* Let me jump with W and attack with Space.

**What the AI produced:**
* W jumps now, and Space attacks. J still attacks too.
* A separate Continue action for the painting screen. It used the jump key before, so "Press Space to continue" would have stopped working.
* The new keys in the main menu text, the HLD, CLAUDE.md, the specs and the playtests.

**Accepted:**
* J stays as a second attack key.

**Changed (and why):**
* Nothing this session.

**Rejected (and why):**
* Nothing this session.

**How I verified it:**
The AI ran all the playtests again with the new keys (193 checks). All of them passed with an empty Console. New checks test that Space doesn't jump, that J still attacks, and that only Space leaves the painting screen.

**Time spent:** About 20 minutes


## 2026-12-25 · Session 25 · Art style guide and asset plan (HA04)

**Goal:** Start HA04. Decide how the whole game looks and plan every asset before I generate anything.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Start HA04 from the brief and the lectures, and explain how it relates to the final project.
* Set the art direction to pixel art, and show the proposed palette before it is approved.
* Redesign the enemies so they come from the story and the world of painting. Keep the grey duck and use an old paint pot as the Shooter.
* Sketch the rooms before writing any background prompts.
* Change the boss and Room 1. Use the dust sheet boss, and let it hold a brush.
* Write the background prompts, with a front door and small, faint stairs in the entrance hall.

**What the AI produced:**
* Quick sketches drawn in code: the 8 colors, several enemies and bosses, and all the rooms with their real platforms.
* Docs/ArtStyle.md with the six parts of the style guide, the style block and tech blocks, and the asset list for the whole game.
* 11 image prompts (the painter, two enemies, the boss, the painting and six backgrounds) and one music prompt.
* A review of the guide by separate AI reviewers, before any free image was used.

**Accepted:**
* Pixel art with 8 colors. The rooms and the enemies are grey, and only the painter and the painting are colorful.
* The grey duck as the Chaser and the old paint pot as the Shooter.
* The entrance hall as Room 1, so the game is one trip through the painter's house.

**Changed (and why):**
* The first enemies were plain monsters. I asked for new ones, because they had nothing to do with the story.
* The boss was a grey copy of the painter. I asked for other ideas and chose the figure under an old dust sheet, from three options.
* I asked for a brush in the boss's hand. The brush also shows which attack comes next.
* Room 1 was the old studio. I compared three new rooms and chose the entrance hall. The studio is now only on the menu and the painting screens.
* After the review: several prompts contradicted themselves. For example, the painting had to be happy and dark at the same time, and the gallery needed picture frames but the prompt said "no frame".
* After the review: the guide now lists what has to change in the game before real art fits, such as enemies that turn around and sprites that aren't stretched.

**Rejected (and why):**
* The ink blot and the paint tube as enemies. I asked for other ideas from the story instead.
* The dead apple tree as the Shooter, because I didn't like it and wanted something related to paintings.
* The palette as the Shooter, which was the AI's favorite. I chose the paint pot with the worn brushes.

**How I verified it:**
I compared the sketches of the colors, the enemies, the boss and the rooms, and chose or changed each one before it went into the guide. The AI checked that every generated asset has a prompt, that all image prompts use the same style block, and that only the 8 colors appear. Separate AI reviewers compared the guide with the HA04 brief, the scenes and the scripts, and the problems they found were fixed. Nothing was tested in Play Mode, because the game itself didn't change.

**Time spent:** About 40 minutes


## 2026-12-25 · Session 26 · The painter and the duck (HA04)

**Goal:** Generate the first two characters, the painter (the anchor for all other art) and the grey duck, and get them ready for Unity.

**Model:** Claude Opus 5.6 (Claude Code desktop app) for the sketches, prompts, checks and clean-up. Retro Diffusion for the images: RD Lite for both characters, and RD Core for one duck that wasn't used.

**Key prompts (summarised):**
* The image prompts `painter` and `duck` from Docs/ArtStyle.md, pasted into Retro Diffusion as they are.
* Check the generated images against the style guide.
* Clean up painter 3 in code (hair and trousers) and test it in Unity.
* Draw a duck sketch first, as a reference image for the tool.
* Try RD Lite before using the AI's own drawing of the duck.
* Use the cleaned-up duck, import it, test it in the rooms and log it.

**What the AI produced:**
* Reference sketches drawn in code for the painter and the duck, and palette files with only our colors.
* A clean-up in code of the two images I generated, and the import into Unity.
* Docs/AssetLog.md with a line for each asset, prompt notes in Docs/ArtStyle.md, and an Assets section in CLAUDE.md.

**Accepted:**
* The third of four painters.
* The first RD Lite duck, after the clean-up. The eyes and the beak were redrawn in code, and the rest is from the generated image.

**Changed (and why):**
* The painter's trousers stay mid grey, although the prompt says dark grey. Dark ones looked see-through on a dark wall.
* The palette for the duck lost its orange-red, because the first duck got orange eyes and an orange beak.
* The duck's greys were swapped, so its body is dark and its outline is lighter, as in the style guide.

**Rejected (and why):**
* The RD Core duck, because it had too much detail and a dark outline that would disappear in the dark rooms.
* Connecting Claude Code to Retro Diffusion, because it only works with paid balance. I generated the images on the website myself.

**How I verified it:**
I played the game and checked the sprites that I generated. While we were working I also checked the image the AI drew and the palette. The AI checked the size, colors and import settings of both sprites, and tested how they look in the rooms in Play Mode, without saving them in the scenes.

**Time spent:** About 75 minutes


## 2026-12-25 · Session 27 · The paint pot and the Grey (HA04)

**Goal:** Generate the last two characters, the paint pot and the boss, so that all four are ready for the rooms.

**Model:** Claude Opus 5.6 (Claude Code desktop app) for the prompts, checks and Unity tests. ChatGPT (6.3 Astra) for the images.

**Key prompts (summarised):**
* Use ChatGPT for the last two characters instead of Retro Diffusion.
* The image prompts `paint-pot` and `grey` from Docs/ArtStyle.md, pasted into ChatGPT as they are, with the style sheet attached.
* Check each image against the style guide.
* Use ChatGPT's version of the paint pot, move it down one pixel, test it in the rooms and log it.
* Use the Grey unchanged and log it.

**What the AI produced:**
* A style sheet with the finished painter and duck, as the reference image for ChatGPT.
* From ChatGPT, for each character: a large image and a small version in the exact game size.
* A check of size, colors and background for both, the import into Unity, and the lines in the asset log.

**Accepted:**
* ChatGPT's 32 × 32 paint pot.
* The Grey, without any change.

**Changed (and why):**
* The tool for these two characters is now ChatGPT, and the style guide says so.
* Both prompts now tell the tool not to draw the characters from the style sheet.
* The paint pot was moved down one pixel, because it would have floated above the platform.

**Rejected (and why):**
* The paint pot that Claude Code shrank from the large image. Its brushes looked like candles, and ChatGPT's version was rounder.

**How I verified it:**
I looked at the pictures of both characters next to the others and in the rooms. I also opened both sprites in Unity and checked their import settings. The AI checked the size, colors and background of both files, and tested them in Play Mode without saving them in the scenes.

**Time spent:** About 20 minutes


## 2026-12-25 · Session 28 · Plan for the characters in the game (HA04)

**Goal:** Write the spec and the plan for putting the four finished characters into the rooms in place of the squares.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the `/plan-feature` skill and two reviewer agents.

**Key prompts (summarised):**
* Plan the characters step: ask me the design questions, then write the spec and the plan, without changing the game.
* My answers to five design questions about the hit flash, the boss after a hit, the painter at 0 HP, the movement, and the art for the brush stroke and the blobs.
* Approve the spec and the plan.

**What the AI produced:**
* Pictures of the choices, made from the real sprites: the hit flash, the painter at 0 HP and the Grey's poses with its brush.
* Docs/Specs/characters.md with 20 acceptance criteria, and Docs/Plans/characters.md with five tasks.
* A review of both drafts by two other agents, and the corrections.

**Accepted:**
* Enemies flash cream and the painter flashes orange-red.
* The Grey blinks while it can't be hurt, and the painter loses its color at 0 HP.
* A small bob while walking, a shake before the pot shoots, and pixel art for the stroke and the blobs in this step.

**Changed (and why):**
* The Grey carries its brush on its back while it rests, not in front like a staff, because there it would cover the eye.
* The blink got a little slower after the review, so that it ends exactly when the Grey can be hurt again.
* The plan runs more of the older checks, because the painter changes in every room.

**Rejected (and why):**
* One flash color for everyone, because then you can't tell who was hit.
* The dark tint at 0 HP, because the painter would be hard to see on dark walls.
* Pictures that only slide and turn, because walking would look like gliding.

**How I verified it:**
I checked the pictures of the choices before I decided. As in every session, I also check the images in the game and test it by playing. The new looks aren't built yet, so I will play them after each task. The AI compared the numbers with the configs, and two reviewer agents checked both files against the code, the older specs and the tests. Nothing in the game changed.

**Time spent:** About 10 minutes


## 2026-12-25 · Session 29 · The painter in the game (HA04)

**Goal:** Build task 1 of the characters plan: the real painter in all five rooms, in place of the grey square.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the `/implement-feature` skill.

**Key prompts (summarised):**
* Build the approved plan for the characters, one task at a time, and stop after each task so that I can check and commit it.

**What the AI produced:**
* `CharacterArt.cs`, one small script that turns, bobs, shakes, flashes and blinks the picture of a character while its hit box stays still.
* A small shader for the hit flash, and `painter-grey`, the painter without color for 0 HP.
* The painter in all five rooms, 35 new play-test checks, and the changes in three older specs.

**Accepted:**
* The painter in all five rooms, with the orange-red flash and the grey picture at 0 HP.

**Changed (and why):**
* The painter no longer bobs in the first moment of a jump. Unity still reported the floor for one physics step, and a check found it.

**Rejected (and why):**
* The old red tint and the dark marker for the facing, because the picture itself now shows both.

**How I verified it:**
I played the game with the new painter and checked everything myself before committing. The AI compared all hit boxes with the ones from before, tested the painter in Play Mode, and ran the older checks for the rooms, the boss and the whole game again. The Console stayed clean.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 30 · The duck and the paint pot in the game (HA04)

**Goal:** Build task 2 of the characters plan: the real duck and paint pot in Rooms 1 to 4, in place of the squares.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the `/implement-feature` skill.

**Key prompts (summarised):**
* Add my own play test to the last Dev Log entry before I commit it.
* Start task 2, the duck and the paint pot.
* Make the shake of the paint pot stronger.

**What the AI produced:**
* The duck turns toward where it walks and bobs. The paint pot turns toward the painter and shakes for a moment before each shot.
* A cream flash for both after a hit.
* Glowing eyes for Room 4, cut out of the finished pictures, so they lie exactly on the eyes.
* New play-test checks for both enemies, and the changes in three older specs.

**Accepted:**
* Both enemies with their pictures, the cream flash and the glowing eyes.

**Changed (and why):**
* The paint pot now shakes 2 pixels to each side instead of 1, because the first version was too weak as a warning.
* A few of the new checks were wrong at first, not the game. One placed the painter just outside the distance at which the duck notices, and one tested a duck that was switched off.

**Rejected (and why):**
* The old glowing squares in Room 4, because they didn't fit the eyes in the pictures.

**How I verified it:**
I played the rooms, looked at both enemies and found the shake of the pot too weak. The AI compared all hit boxes with the ones from before, tested both enemies in Play Mode, and ran the older checks for Rooms 2 to 4 and the whole game again. Rooms 2 and 3 needed a second run, because the test keys didn't reach the game in the first one.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 31 · The brush stroke and the paint blobs (HA04)

**Goal:** Build task 3 of the characters plan: real pictures for the brush stroke and the paint blobs, in place of the squares.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the `/implement-feature` skill.

**Key prompts (summarised):**
* Task 2 is committed, so build task 3, the brush stroke and the blobs, and then stop.
* Make the brush stroke thinner, so it covers less of the duck.

**What the AI produced:**
* A sky blue brush stroke and two round paint blobs, drawn in code with the colours of the palette.
* The stroke is mirrored to the side of the swing. The bigger blob is for the boss.
* New play-test checks that compare the stroke and the pot's blob on the screen with the pictures, pixel by pixel.

**Accepted:**
* The three pictures, with the same hit boxes as before.

**Changed (and why):**
* One new check measured the hit box of a blob too early, before Unity had given it its size. It now waits for one physics step.

**Rejected (and why):**
* The first brush stroke. It was too thick and covered the duck. The new one fills about a quarter of the hit box instead of half, and the hit box stayed the same.

**How I verified it:**
I looked at the stroke in the game and found it too thick. The AI compared the hit boxes in the rooms with the ones from before, tested the stroke and the blobs in Play Mode, and ran the older checks for Rooms 2 to 4, the boss and the whole game again.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 32 · The Grey in the game (HA04)

**Goal:** Build task 4 of the characters plan: the real boss with its dust sheet, brush and eye, in place of the square.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the `/implement-feature` skill.

**Key prompts (summarised):**
* Task 3 is committed, so build task 4, the Grey, and then stop.
* Make the blinking of the Grey calmer.

**What the AI produced:**
* The Grey as a picture, with an eye that shows the attack: yellow for the dash, cream for the slam, orange-red for the shots. While it rests, the hood is empty.
* A big worn brush, drawn in code. It has its own place for every attack, and the shots come out of its bristles.
* It blinks cream for the 0.6 s in which it can't be hurt.
* New play-test checks for all of this, and the change of the boss spec.

**Accepted:**
* The six poses, first as a sketch and then in the game.

**Changed (and why):**
* The Grey now blinks two times instead of three, because the first version was too nervous. The 0.6 s of protection stayed.
* The old boss checks now look for the new colours. Their times and distances stayed the same.

**Rejected (and why):**
* The old red after a hit, because all enemies flash cream now, and the white eye, because white isn't in the palette.

**How I verified it:**
I looked at the Grey in the game and found the blinking too nervous. The AI compared the hit boxes with the ones from before, tested the Grey in Play Mode, and ran the older checks for the boss and the whole game again.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 33 · Camera test and the last check of the characters (HA04)

**Goal:** Finish the characters plan with task 5: test the Pixel Perfect Camera and check the whole game once more.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the `/implement-feature` skill.

**Key prompts (summarised):**
* Task 4 is committed, so do task 5, the camera test and the whole game, and then stop.

**What the AI produced:**
* Pictures of the same moment in Room 2 without the Pixel Perfect Camera and with three of its settings. Nothing in the game changed.
* The result of the test in the style guide, and a shorter list of what is left to build.

**Accepted:**
* Nothing yet. I decide about the camera in the step with the backgrounds.

**Changed (and why):**
* The build list in the style guide. The points about the characters are done, so they are gone from it.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I checked the characters in the game myself. The AI compared all hit boxes and config values with the ones from before the characters, and ran every play test again.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 34 · Review of the characters branch (HA04)

**Goal:** Let a fresh agent review the whole characters branch before the pull request.

**Model:** Claude Opus 5.6 (Claude Code desktop app), with the rules of the `/review-feature` skill in a fresh subagent.

**Key prompts (summarised):**
* Review the whole branch with a fresh agent that runs the tests, reports and changes nothing.
* Correct the four old lines it found.

**What the AI produced:**
* A review with the verdict "ready for a pull request": all 20 criteria of the spec are met, and there is one finding.
* The correction of four lines in the brush-attack spec.

**Accepted:**
* The finding. The spec still described the red player, the facing marker and the placeholder stroke.

**Changed (and why):**
* Only these four lines, because the game itself was right.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I checked the corrected lines myself. The review agent ran all seven play-test files itself, and all 283 checks passed. The AI that built the feature checked the finding in the spec before correcting it.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 35 · The painting (HA04)

**Goal:** Generate the painting, the most important picture of the game.

**Model:** Gemini and ChatGPT for the images, Claude Opus 5.6 (Claude Code desktop app) for the prompt and the checks.

**Key prompts (summarised):**
* The saved prompt `painting` (style v1) with the enlarged painter as the reference image, in both tools.
* Check the image I chose against the style guide.
* Make the tree and the pond smaller, so they fit their parts.

**What the AI produced:**
* More than three images from ChatGPT and four from Gemini.
* A version of the chosen image for the game, in the 8 palette colours and cut to 190 × 114 pixels.

**Accepted:**
* One image from Gemini. I liked it best.

**Changed (and why):**
* The dark green shadows became green and the brown wood became orange-red, because these colours aren't in the palette.
* The tree and the pond are redrawn smaller. They were wider than their parts, so a piece of the tree would have appeared one room too early.

**Rejected (and why):**
* All the other images, because I liked the chosen one more.

**How I verified it:**
I compared the images from both tools and chose one. The AI measured its pixel grid, its colours and the position of each thing in the five parts. It isn't in the game yet.

**Time spent:** About 15 minutes


## 2026-12-27 · Session 36 · Background for Room 1 (HA04)

**Goal:** Generate the entrance hall, the background of Room 1.

**Model:** Gemini for the image, Claude Opus 5.6 (Claude Code desktop app) for the prompt, the changes and the test in Unity.

**Key prompts (summarised):**
* The saved prompt `bg-room01` (style v1) with the enlarged painter as the reference image.
* Check the image I chose for the first room.

**What the AI produced:**
* The entrance hall from Gemini.
* A version for the game, 512 × 256 pixels in three greys, and pictures of it in Room 1 behind the real characters.

**Accepted:**
* The image I chose. It is flat and dark and has only greys, as the prompt asks.

**Changed (and why):**
* The wallpaper stripes are gone, because they were too strong behind the characters.
* The right portrait hangs higher, because the paint pot stood exactly in front of it.

**Rejected (and why):**
* The version with near-black stripes, for the same reason.

**How I verified it:**
I chose the image. The AI put it into Room 1 as a test, without saving the scene, and checked that every character is easy to see where it starts. It isn't in the game yet.

**Time spent:** About 10 minutes


## 2026-12-27 · Session 37 · Background for Room 2 (HA04)

**Goal:** Generate the picture gallery, the background of Room 2.

**Model:** Gemini for the image, Claude Opus 5.6 (Claude Code desktop app) for the prompt, the changes and the test in Unity.

**Key prompts (summarised):**
* The saved prompt `bg-room02` (style v1) with the enlarged painter as the reference image.
* Check the image I downloaded for Room 2.

**What the AI produced:**
* The picture gallery from Gemini.
* A version for the game, 704 × 368 pixels in three greys, and pictures of it in Room 2 behind the real characters.

**Accepted:**
* The image I chose. It has the crack, the crooked empty frames and a calm wall.

**Changed (and why):**
* More plain wall on the left and at the top, because the image was smaller than the room. The crack now ends above the gap in the floor.
* Two frames at the edges are gone, because the image cut them off.
* Three frames moved, because two frames touched the paint pots.
* The light line low on the wall is dark now, because it ran through the duck's head.

**Rejected (and why):**
* Scaling the image up to the full width, because the pixels would become uneven.

**How I verified it:**
I chose the image. The AI put it into Room 2 as a test, without saving the scene, and checked that every character is easy to see where it starts. It isn't in the game yet.

**Time spent:** About 10 minutes


## 2026-12-29 · Session 38 · Background for Room 3 (HA04)

**Goal:** Generate the stairwell, the background of Room 3.

**Model:** Gemini for the images, Claude Opus 5.6 (Claude Code desktop app) for the prompt, the redrawing and the tests in Unity.

**Key prompts (summarised):**
* The saved prompt `bg-room03` (style v1) with the enlarged painter as the reference image.
* The same prompt with one more sentence: nothing else is in the room.
* Check both images in the real room, then keep the version where the stairs are only thin lines.

**What the AI produced:**
* Two stairwells from Gemini.
* Two versions of the second one for the game, 704 × 368 pixels in three greys, and pictures of them in Room 3 behind the real characters.

**Accepted:**
* The second image, with stairs made of thin lines.

**Changed (and why):**
* The windows and the stairs are redrawn in code, because the pixels in the file weren't even.
* The black area under the stairs is gone, because it looked like ground the player can walk on.

**Rejected (and why):**
* The first image. It had blue windows, green plants, bricks and rubble. The duck and the platforms were hard to see, and colour should only come back with the painting.

**How I verified it:**
I compared both versions in pictures of the real room and chose one. The AI made these pictures in Unity without saving the scene. It isn't in the game yet, and it wasn't tested in motion.

**Time spent:** About 20 minutes


## 2026-12-29 · Session 39 · Background for Room 4 (HA04)

**Goal:** Generate the cellar, the background of the dark Room 4.

**Model:** Gemini for the image, Claude Opus 5.6 (Claude Code desktop app) for the prompt, the changes and the test in Unity.

**Key prompts (summarised):**
* The saved prompt `bg-room04` (style v1) with the enlarged painter as the reference image.
* Check the image I downloaded for Room 4.

**What the AI produced:**
* The cellar from Gemini.
* A version for the game, 704 × 368 pixels in three greys, and pictures of it in Room 4, with the light on and in the dark.

**Accepted:**
* The image I chose. The covered statues fit the scariest room, and they have no eyes, so they don't look like enemies.

**Changed (and why):**
* The wall is wider and higher, because the image was smaller than the room. It has a fourth arch now.
* The third arch is empty, because the duck was hard to see in front of a statue.
* Most light edges on the bricks are gone, so the wall is calmer.

**Rejected (and why):**
* The version with four statues, because of the duck.

**How I verified it:**
I chose the image. The AI put it into Room 4 as a test, without saving the scene, and started the game for a moment to see it with only the painter's light. The eyes and the blobs are easy to see in the dark. It isn't in the game yet.

**Time spent:** About 15 minutes


## 2026-12-29 · Session 40 · Background for the boss hall (HA04)

**Goal:** Generate the great hall, the background of the boss room.

**Model:** Gemini for the image, Claude Opus 5.6 (Claude Code desktop app) for the prompt, the changes and the test in Unity.

**Key prompts (summarised):**
* The saved prompt `bg-hall` (style v1) with the enlarged painter as the reference image.
* Check the image I downloaded for the boss hall.
* Change only the curtains and show the room again.

**What the AI produced:**
* The great hall from Gemini.
* A version for the game, 704 × 368 pixels in three greys, and pictures of it in the boss room with the painter, the Grey and the painting, once in grey and once in colour.

**Accepted:**
* The image I chose. It has the big curtains and an empty wall for the painting.

**Changed (and why):**
* The candlestick, the rubble, the chair, the plant and the coloured sparks are gone. They weren't in the prompt, and colour should only come back with the painting.
* Both curtains are drawn new in code, tied back with a rope and torn at the bottom. The ones from Gemini were brighter than the characters and looked like tree trunks.

**Rejected (and why):**
* The first corrected version of the curtains. It was only darker and smoother, and I didn't like it.

**How I verified it:**
I chose the image, looked at the test pictures and asked for new curtains. The AI put it into the boss room as a test, without saving the scene, and hung the painting on the wall to check that it fits between the curtains. It isn't in the game yet.

**Time spent:** About 20 minutes


## 2026-12-29 · Session 41 · Background for the menu and the painting screens (HA04)

**Goal:** Generate the studio, the last of the seven images.

**Model:** Gemini for the image, Claude Opus 5.6 (Claude Code desktop app) for the prompt, the changes and the test in Unity.

**Key prompts (summarised):**
* The saved prompt `bg-studio` (style v1) with the enlarged painter as the reference image.
* Check the image I downloaded for the studio.
* Rework the studio in code and show it again.

**What the AI produced:**
* The studio corner from Gemini.
* Two versions for the game, 640 × 360 pixels: first the corrected image, then a new drawing in code. Pictures of both behind the menu, the painting screen and the Ending, with the painting in its frame.

**Accepted:**
* The layout of the image I chose: window and covered canvas on the left, lamp on the right, and an empty middle for the painting and the texts.

**Changed (and why):**
* The whole corner is drawn new in code with the same layout. The pixels have the same size as in the bigger rooms now, the window is straight and the light around the lamp is soft.
* The floor line is higher, because "Press Space to continue" was hard to read on it.

**Rejected (and why):**
* The first corrected version of the image. I asked for a rework.

**How I verified it:**
I chose the image, looked at the test pictures and asked for a rework. The AI put the new version behind the three screens as a test, without saving the scenes, and checked that the texts, the buttons and the painting fit. It isn't in the game yet.

**Time spent:** About 20 minutes


## 2026-12-29 · Session 42 · Planning how the images go into the game (HA04)

**Goal:** Plan how the seven finished images are built into the game.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Plan the feature `backgrounds` with the plan-feature skill: ask me the open design questions, then write the spec and the plan.

**What the AI produced:**
* `Docs/Specs/backgrounds.md` with 16 criteria and `Docs/Plans/backgrounds.md` with 5 tasks.
* Comparison pictures for each question, taken in the real scenes without saving them.

**Accepted:**
* Pixels of equal size in Rooms 2 to 4 and the boss room, even if their edges are a little soft.
* The camera in Room 1 a little further away, so the pixels are really sharp there.
* A light line on top of the floors and platforms, because the new walls are almost as dark as the platforms.

**Changed (and why):**
* The frame of the painting is carved and grey, but golden on the Ending when all 5 parts are painted. The AI recommended grey everywhere.

**Rejected (and why):**
* The final platform pictures in this step. The step would be about twice as big, so they come next.

**How I verified it:**
I compared the pictures for each question and chose. The AI looked up which older checks measure places that change and listed them in the plan. Nothing in the game has changed yet.

**Time spent:** About 20 minutes


## 2026-12-29 · Session 43 · Backgrounds in Rooms 1 to 3 (HA04)

**Goal:** Build task 1 of the backgrounds plan: the real walls of Rooms 1 to 3.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Approve the spec and the plan, build task 1 after my commit, then stop.

**What the AI produced:**
* The pictures `bg-room01` to `bg-room03` in their rooms, behind everything else.
* A light line on top of every floor and platform, and a near-black gap in Room 2.
* The camera in Room 1 a little further away, with walls up to the edges of the screen.
* A new checks file, `backgrounds.cs`, with 13 checks.

**Accepted:**
* The task as planned.

**Changed (and why):**
* Nothing. The task was built as the plan says.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I tested everything myself before the commit. The AI ran the 13 new checks and the older ones for the whole game, Room 2, Room 3 and the characters. All passed, with no errors in the Console. Every hit box and every config is the same as before. One check of Room 4 fails for now, because it compares its brightness with the old plain wall of Room 3. Task 2 changes that check together with Room 4.

**Time spent:** About 20 minutes


## 2026-12-29 · Session 44 · Background in Room 4 (HA04)

**Goal:** Build task 2 of the backgrounds plan: the cellar in the dark Room 4.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build task 2 after my commit, then stop: the cellar picture and the light lines in the dark.

**What the AI produced:**
* The picture `bg-room04` on the back wall. It is dark like the rest of the room and appears in the painter's light.
* A light line on top of the floor and the three ledges.

**Accepted:**
* The task as planned.

**Changed (and why):**
* Three checks of Room 4 and their criteria in the spec. The wall is a picture now, so they compare it with the picture's own colours and look for the light lines, not for the old plain grey.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I checked Room 4 myself before the commit. The AI ran all checks of Room 4, the new background checks, the characters and the whole game from the menu to the Ending. All 181 passed, with no errors in the Console. Every hit box and every config is the same as before. It also looked at pictures from the running game, in the dark and lit.

**Time spent:** About 15 minutes


## 2026-12-29 · Session 45 · The real painting on three screens (HA04)

**Goal:** Build task 3 of the backgrounds plan: the studio, the painting and its frames on the menu, the painting screen and the Ending.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build task 3 after my commit, then stop: studio, real painting and frames on the three screens.
* Move the cloud over the house so it fits inside part 2.

**What the AI produced:**
* The studio behind all three screens.
* The real painting instead of the coloured squares: a grey copy, five parts that get their colour one after another, and the carved grey frame.
* The golden frame on the Ending. It only appears when all 5 parts are painted. This needed a few lines in `EndingScreen.cs`.

**Accepted:**
* The task as planned.

**Changed (and why):**
* The older specs of these screens and the numbers for the brush wipe in the core loop check, because the painting has a new size.
* The first version of the new check was wrong. It didn't know that the corners of the frame cover a little of the painting.
* The cloud over the house. Its right end lay in part 3 and stayed grey after Room 2. It is now further left and 4 pixels narrower, so it lies completely in part 2.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I checked the change of the cloud myself before the commit, and it looks better. The AI ran the background checks, the whole game from the menu to the Ending and the check for a double Enter. All 111 passed, with no errors in the Console. After the change of the cloud it ran the background checks and the whole game again. Every hit box and every config is the same as before. It also looked at pictures of the three screens from the running game.

**Time spent:** About 35 minutes


## 2026-12-29 · Session 46 · The great hall and the painting in the boss room (HA04)

**Goal:** Build task 4 of the backgrounds plan: the boss room.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build task 4 after my commit, then stop: the great hall, the grey painting, and the colour that returns with every hit.
* Make the curtains darker and simpler, so the Grey is easier to see.

**What the AI produced:**
* The great hall in the boss room, with the painting in its grey frame between the curtains. The old landscape made of squares is gone.
* A small shader that mixes the grey and the coloured painting. `ColorReturn.cs` tells it how much colour is back. Before, it changed the colours of the squares.
* A light line on the floor.

**Accepted:**
* The task as planned.

**Changed (and why):**
* The two places where the boss check measures the colour, because the painting is smaller than the old landscape. The spec of the boss now describes the hall and the painting.
* The first version of the shader had an error. One file with Unity's colour functions was missing.
* The curtains. They were as dark grey as the Grey's cloak. Now they are near black like the wall, with only a few thin lines, and the Grey stands out.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I checked the darker curtains myself before the commit, and they look better. The AI ran the background checks, the boss, the characters and the whole game from the menu to the Ending. All 240 passed, with no errors in the Console. After the change of the curtains it ran them again. The first time the game got no keys for a while, so some boss and character checks failed. In the next runs all of them passed. At 6 of 12 HP the painting has exactly half of its colour. Every hit box and every config is the same as before. It also looked at pictures of the fight at 12, 6 and 0 HP.

**Time spent:** About 30 minutes


## 2026-12-29 · Session 47 · Even pixels and the last check of the backgrounds (HA04)

**Goal:** Build task 5, the last one of the backgrounds plan: all pixels equally big in Rooms 2 to 4 and the boss room, then every check once more.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build task 5 after my commit, then stop: even pixels in four rooms, then run every check again.
* Make both suggested changes to the play tests, then rerun all checks.

**What the AI produced:**
* Unity's Pixel Perfect Camera in Rooms 2 to 4 and the boss room. The rooms show the same part as before.
* New checks: the size of the view, no black border, and equally big pixels, also while the painter runs.
* An enlarged picture of the same moment with and without it.

**Accepted:**
* The task as planned.

**Changed (and why):**
* One place in the new check. In Room 3 it looked for the wall where the door is.
* The Room 4 check now takes its picture at 1920 × 1080. At 960 × 540 the new camera mixes neighbouring pixels, so the yellow of the duck's eyes was slightly wrong. The expected colours are the same.
* The play tests now keep the keys on when another app is in front. Before, Unity gave the game no keys then, and the boss check failed.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I ran the game myself before the commit and checked that it works. The AI ran all eight checks files again after the last change. All 358 checks passed with 0 errors and 0 warnings, while another app was in front the whole time. Every hit box and every config is the same as before the backgrounds.

**Time spent:** About 55 minutes


## 2026-12-29 · Session 48 · Review of the backgrounds and two small fixes (HA04)

**Goal:** Review the whole backgrounds branch against its spec, then fix what I choose.

**Model:** Claude Opus 5.6 (Claude Code desktop app). The review ran in a fresh subagent that had not seen the building chat.

**Key prompts (summarised):**
* Review the backgrounds branch after my commit.
* Fix both findings: move the two clouds and correct the old notes. Then run the checks of the painting again.

**What the AI produced:**
* A review with no "must fix" and two small findings. All 16 criteria are met.
* A new check: no cloud is cut by the border between two parts. It failed before the fix.
* The painting, its parts and its grey copy with the two clouds moved.

**Accepted:**
* Both findings.

**Changed (and why):**
* The cloud over the pond is 4 pixels further right, and the cloud over the easel 6 pixels. Before, a small piece of each one got its colour one room too early.
* The sizes of the painting in the art guide and one line about the camera in the player movement spec. Both were old.

**Rejected (and why):**
* Nothing. On a screen that isn't 16:9, Rooms 2 to 4 and the boss room show black bars at the top and bottom, or at the sides on a wider screen. The whole room stays visible, so this was left as it is.

**How I verified it:**
I checked the two clouds myself, and they look better. The review ran all eight checks files, and all 358 checks passed. After the fix the AI ran the background checks, the whole game from the menu to the Ending, the check for a double Enter and the boss again. All 169 passed, with no errors in the Console. It also looked at pictures of the painting screen after Rooms 3 and 4 from the running game. Nobody has tested a real build yet.

**Time spent:** About 40 minutes


## 2026-12-29 · Session 49 · Second review, merge and the plan for the sound (HA04)

**Goal:** Finish the backgrounds with a short review of the last fix and the pull request, then plan sound and music.

**Model:** Claude Opus 5.6 (Claude Code desktop app). The review ran in a fresh subagent.

**Key prompts (summarised):**
* Review only the last commit and write the pull request text if it is clean.
* Plan sound and music: ask me the design questions first, then write the spec and the plan. Build nothing yet.

**What the AI produced:**
* A review of the two moved clouds with no "must fix" and three small notes. One is corrected in Session 48. The other two are in task 1 of the new plan.
* The title and the description of pull request 9. I merged it.
* `Docs/Specs/sound.md` and `Docs/Plans/sound.md`: one music track, 28 sound effects and two jingles, in six tasks.

**Accepted:**
* My five decisions: one track with three moods, soft and dark retro sounds, a different warning for each attack of the boss, music that goes quiet for a jingle and then carries on, and no volume setting in HA04.

**Changed (and why):**
* The asset list had one warning sound for the boss. The spec has three, so I can hear which attack comes.
* The promise in the HLD of faster music in fights. With one track, the music is only faster in the boss room.

**Rejected (and why):**
* A second music track, realistic sounds, a rattle before each shot of a paint pot and a mute key. They cost more work or free tries than they give, or they aren't needed for HA04.

**How I verified it:**
The AI compared the length of each planned sound with the real times in the configs. It found that the two paint pots of a room always shoot at the same moment, so that sound plays only once. It read the prices page of Stable Audio: the free plan has a commercial licence and about 12 tracks a month.

**Time spent:** About 35 minutes


## 2026-12-29 · Session 50 · The 30 sound files (HA04)

**Goal:** Build task 1 of the sound plan: all sound effects and both jingles as files, and the two small leftovers of the backgrounds review.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Approve the spec and the plan. Make the 30 sounds after my commit, then stop so I can listen to them.

**What the AI produced:**
* `ArtSource/sounds.py`, a script that makes every sound from a few numbers, and the 30 `.wav` files with the import settings of the style guide.
* A page outside the project with a play button for each sound.
* A better check for cut clouds. It now also reads the five cut parts of the painting.

**Accepted:**
* All 30 sounds as they are.

**Changed (and why):**
* Several boss sounds, above all the warning before the slam. Most of their sound was so deep that laptop speakers hardly play it.
* The import setting that makes mono files louder is off, so Unity keeps the loudness of the script.
* The specs of the menu and the Ending no longer mention the placeholder square.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I listened to the sounds on the page, and all of them are fine. The AI measured all 30 files: the length against the spec, the loudness, clicks at the start and the end, and how deep they are. Unity has all of them as mono, Decompress On Load and ADPCM. The new cloud check finds the old cut parts, and all 76 background checks pass. The AI can't hear, so it couldn't judge how the sounds sound.

**Time spent:** About 30 minutes


## 2026-12-29 · Session 51 · The sound player and the painter's sounds (HA04)

**Goal:** Build task 2 of the sound plan: the part of the game that plays all sounds, and the first sounds in the game.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* All 30 sounds are fine. Go on with the next task after my commit.

**What the AI produced:**
* `SoundConfig` with the file, volume and random pitch of all 30 sounds, and `SoundPlayer`, which plays them and stays while scenes load. The prefab `Sound` is in all 8 scenes.
* The painter's sounds: footsteps, jump, landing, brush swing, hurt, fall and the lose jingle.
* 19 new sound checks for Play Mode.

**Accepted:**
* One footstep at each bob of the picture, so the sound and the picture fit together.

**Changed (and why):**
* Saving the scenes also stored a wrong camera view in Rooms 2 to 4 and the boss room. The AI saw it in the diff and put it back.
* Two mistakes in the new checks: one filled the Console with warnings, and one listened for only 6 milliseconds and reported silence.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I played the game and listened, and the sounds are fine. The AI ran the 19 sound checks and the older checks for the characters, Room 2 and the core loop: 188 of 188 pass, and the Console is clean. All hit boxes and the older configs are the same as before. The AI can't hear the game.

**Time spent:** About 45 minutes


## 2026-12-29 · Session 52 · Sounds for the enemies and the rooms (HA04)

**Goal:** Build task 3 of the sound plan: the sounds of the ducks, the paint pots, the blobs, the doors and the light in Room 4.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Task 2 is committed, so build task 3. What is still left after that and after the sound feature?

**What the AI produced:**
* The sounds in the game: the duck notices me, jumps over the gap and dies, a pot shoots and dies, the brush hits something, a blob splashes or is washed away, a door opens, and the light in Room 4 grows.
* 14 new sound checks.
* A list of what is left for this assignment.

**Accepted:**
* Two pots that shoot at the same moment make one sound, as the spec says.

**Changed (and why):**
* Nothing. All sounds and volumes are as planned.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I tested the sounds of the enemies and the rooms, and they are fine. The AI ran all 33 sound checks and the older checks of Rooms 2, 3 and 4, and all of them pass with a clean Console. All hit boxes and configs are the same as before. The AI can't hear the game.

**Time spent:** About 30 minutes


## 2026-12-29 · Session 53 · The sounds of the boss (HA04)

**Goal:** Build task 4 of the sound plan: a warning sound for each attack of the Grey, and the sounds of its attacks, its hits and its defeat.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build task 4 after my commit of task 3, then stop so I can test it.

**What the AI produced:**
* Three different warnings that start together with the eye colour, and the sounds of the dash, the shots, the landing, a hit and the defeat.
* 8 new sound checks for the boss fight.

**Accepted:**
* A hit while the boss blinks makes only the sound of the swing, so I can hear that it is protected.

**Changed (and why):**
* When the boss dies, its blobs now vanish without a sound. Before, they sounded as if the brush had washed them away.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I tested the sounds of the boss fight, and they are fine. The AI first ran the new check with the old blobs, and it failed as it should. After the fix all 41 sound checks and all 40 older boss checks pass with a clean Console. The warnings start in the same frame as the eye colour and end about 0.06 seconds before the attack. All hit boxes and configs are the same as before. The AI can't hear the game.

**Time spent:** About 25 minutes


## 2026-12-29 · Session 54 · The sounds of the menu, the painting screen and the Ending (HA04)

**Goal:** Build task 5 of the sound plan: the buttons, the new part of the painting, Space to continue and the win jingle.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build task 5 after my commit of task 4, then stop so I can test it.

**What the AI produced:**
* Sounds for selecting and pressing a button, for the wipe on the painting screen and for Space, and the win jingle on the finished Ending.
* 10 new sound checks for these screens.

**Accepted:**
* A menu opens without a sound, also when the mouse already rests on a button.

**Changed (and why):**
* One new check showed a wrong time in its text. The result was right, and the AI corrected the text.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I tested the sounds of the menu, the painting screen and the Ending, and they are fine. The AI ran all 51 sound checks and the older checks for the double Enter, the core loop and the backgrounds: 180 of 180 pass with a clean Console. All hit boxes and configs are the same as before. The sound of the Quit button isn't checked, because Quit stops the game at once. The AI can't hear the game.

**Time spent:** About 25 minutes


## 2026-12-29 · Session 55 · The music (HA04)

**Goal:** Build task 6 of the sound plan, the last one: find a track and make it the music of the whole game.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Use my Chrome to make the track in Stable Audio.
* Find a free CC0 track instead, and send me two or three links before any download.
* These are annoying. Find something creepy that isn't.
* Download "Lonelyhood" and build the music with it.

**What the AI produced:**
* Six suggestions with their licence and length. For the second three it also measured how many clear notes per minute a track has.
* The music in the game: quiet and muffled on the screens, normal in the rooms, 10 % faster in the boss room, and quiet during the two jingles. It goes on from the same place after a restart.
* 13 new checks for the music.

**Accepted:**
* "Lonelyhood" by yd (CC0). It is calm and gloomy, and its loop stays uncut.
* The AI didn't click in Stable Audio for me, because its terms don't allow automated use.

**Changed (and why):**
* The track is a free one and not made by an AI tool, so the prompt `music-rooms` isn't used.
* The music volumes are 1 and 0.7 instead of 0.5 and 0.35, because the track is very quiet.
* An older check mutes the music now. With music it would always have passed.

**Rejected (and why):**
* "Creepy Ambient Loop", "Ruined City Theme" and "Abandoned Castle Music": annoying after a while.

**How I verified it:**
I listened to the place where the track starts again, and I keep it as it is. I also tested the music in the game, and it is fine. The AI ran all nine checks files: 423 of 423 checks pass with a clean Console, 64 of them for sound and music. The music goes on from the same place after a restart, and it loses no time at the loop. All hit boxes are the same as before the first sound was built, and in the configs only the music numbers are new. The AI can't hear the game.

**Time spent:** About 1 hour


## 2026-12-29 · Session 56 · Review of the sound, and drafts for the rest (HA04)

**Goal:** Review the whole sound branch, fix what matters, and prepare the last two features at the same time.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Review the branch with a fresh agent, and change nothing until I choose.
* Prepare the rest of the homework in parallel.
* Fix both findings, and allow the door's sound in the spec.

**What the AI produced:**
* A review by an agent that didn't write the code: nothing must be fixed, two smaller findings and one question.
* Drafts outside the project, made by two more agents: 13 small pictures with mock-ups of the rooms, the text of the credits screen and a list of three free fonts.
* The two fixes and two new checks.

**Accepted:**
* The music goes on by itself when Unity's sound system restarts. Before, it stayed off until the game was closed.
* If the painter dies right after the last enemy, the door still opens with its sound.
* For the next features: dark stones for the walls, and the font "Not Jam Novel 13" (CC0).

**Changed (and why):**
* Four checks for a silent menu and Ending. They could not notice a button sound from the moment of opening, because they threw it away.

**Rejected (and why):**
* Grey stones for the walls: they nearly disappear into the bricks of Room 4.

**How I verified it:**
I changed the sound output while the game was playing, and the music goes on. The AI first saw the checks fail: the music check because of the real problem, and the repaired ones with the protection in `MenuButton` switched off for a moment. After the fix, all 119 checks for the sound, the menu buttons and the whole game pass with a clean Console. It could only simulate a restart of the sound system.

**Time spent:** About 45 minutes


## 2026-12-29 · Session 57 · Plan for the last pictures and the font (HA04)

**Goal:** Decide how the last placeholders get their real look, and write the spec and the plan.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Plan the last pictures and the font after the sound is merged.
* Only the splash, no drip.

**What the AI produced:**
* `Docs/Specs/tiles-and-ui.md` with 18 criteria, and `Docs/Plans/tiles-and-ui.md` with 4 tasks.

**Accepted:**
* Dark stones, and the font "Not Jam Novel 13".
* A splash for 0.2 seconds where a blob hits the room.

**Changed (and why):**
* One sentence about the repaired checks in Session 56. The second review found it too strong.

**Rejected (and why):**
* The paint drip: orange-red means danger, and falling drops would look like shots.

**How I verified it:**
I chose the walls from mock-ups of the rooms. The AI read the real sizes of all texts, buttons and hit boxes from the scenes, and checked that the font has every character except "…".

**Time spent:** About 20 minutes


## 2026-12-29 · Session 58 · Stones for the rooms (HA04)

**Goal:** Build task 1 of the tiles-and-ui plan: real pictures for all walls, floors, ceilings and platforms.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* I approve the spec and the plan. Build the stones, then stop.

**What the AI produced:**
* `ArtSource/tiles.py`, which draws four pictures in code: `wall`, `floor`, `platform` and `platform-moving`.
* The stones on all 34 walls, floors, ceilings and platforms in the five rooms.
* 17 new checks. They compare every pixel of the stones on the screen with the picture files.

**Accepted:**
* Only what the player can stand on has a bright edge. It is part of the picture now, so the extra lines are gone.

**Changed (and why):**
* Unity had changed the scale of the 12 platforms, so they were only half as high. The list of hit boxes from before and after showed it, and the AI set them back.
* The ceilings are behind the walls now. In the corners it was a matter of chance which one was in front.
* The older checks for the light line and for Room 1 look for the new pictures. With my OK, the Room 4 check compares the floor with its new colour.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I looked at the stones in the game, and they are fine. The AI compared all 62 hit boxes with the list from before: they are the same. All 17 new checks pass, and so do `backgrounds`, `room-02`, `room-03` and `room-04`. In `characters`, one check failed once by one frame and then passed twice in a row.

**Time spent:** About 45 minutes


## 2026-12-29 · Session 59 · Doors and paint splash (HA04)

**Goal:** Build task 2 of the tiles-and-ui plan: real pictures for the doors, and a splash where a paint blob hits the room.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build the doors and the paint splash, then stop.

**What the AI produced:**
* Three pictures in `ArtSource/tiles.py`: `door-closed`, `door-open` and `splash`.
* The door pictures in all five rooms.
* The prefab `PaintSplash` with a small script. `PaintBlob` creates it where it hits the floor, a wall, the ceiling or the door.
* The field `splashTime` in `RoomConfig`, 0.2 seconds.
* 32 new checks for the doors and the splash.

**Accepted:**
* The splash has no hit box, so it can never hurt the player.

**Changed (and why):**
* The doors aren't stretched any more. Their hit boxes have the real size now, 1 × 2.

**Rejected (and why):**
* The paint drip. Orange-red means danger in this game, and falling drops would look like shots.

**How I verified it:**
I looked at the doors and the splash in the game, and they are fine. The AI looked at photos of the doors and splashes from the running game. All 49 checks of this feature pass, and so do `core-loop`, `sound`, `boss` and `room-04`. All 62 hit boxes are the same as before.

**Time spent:** About 20 minutes


## 2026-12-29 · Session 60 · Font, HP drops and buttons (HA04)

**Goal:** Build tasks 3 and 4 of the tiles-and-ui plan: the pixel font for all texts, and real pictures for the HP display and the buttons.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Finish the remaining steps in one go, and tell me when I can try the result.

**What the AI produced:**
* The font "Not Jam Novel 13" as a TextMesh Pro font without smoothing. All 10 texts use it, in cream, in size 39 or 78.
* Four more pictures in `ArtSource/tiles.py`: `hp-full`, `hp-empty`, `button` and `button-selected`.
* `HealthHud` and `MenuButton` swap pictures now instead of colours.
* 19 new checks for the texts, the HP drops and the buttons.

**Accepted:**
* The old standard font left the project, because Unity would put it into every build.

**Changed (and why):**
* The letters were uneven at first. One pixel in the font file is 0.99 instead of 1, so the AI rounded the measurements in the font asset.
* Every text stands a quarter of a pixel off the whole pixels. Otherwise some edges lie exactly between two screen pixels.
* "The journey continues..." has three dots, because the font has no "…".

**Rejected (and why):**
* Nothing.

**How I verified it:**
I looked at it in the game, and everything is fine. The AI looked at photos of the menu, the painting screen, the Ending and the HP drops. All ten checks files pass, 493 checks in total. The 62 hit boxes are the same as before the feature, and in the configs only `splashTime` is new. A fresh agent reviewed the whole branch and found no must-fix problem. The AI corrected its small findings: two outdated lines in older specs, and one picture that the colour check had left out.

**Time spent:** About 40 minutes


## 2026-12-29 · Session 61 · Plan the credits screen (HA04)

**Goal:** Write the spec and the plan for the credits screen, the last feature of HA04.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Plan the credits screen as the last feature of HA04, and name me in it with my full name, Mouhamd Taweel.

**What the AI produced:**
* `Docs/Specs/credits.md` with the whole text of the screen and 9 criteria.
* `Docs/Plans/credits.md` with 2 tasks.

**Accepted:**
* The credits are a scene of their own, with a button in the main menu.

**Changed (and why):**
* The plan also removes the unused emoji pictures of TextMesh Pro. Otherwise they are in every build and need a credit.

**Rejected (and why):**
* Scrolling text. Everything fits on one screen.

**How I verified it:**
The AI compared the text with the asset log: every tool, the music and the font are named.

**Time spent:** About 10 minutes


## 2026-12-29 · Session 62 · Build the credits screen (HA04)

**Goal:** Build the credits screen and its button in the menu, and have both reviewed.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* Build the credits screen, run the checks and have the branch reviewed without stopping in between. Tell me when it is ready for my test.
* Delete the unused EmojiOne files together with the setting that points to them, and correct the outdated descriptions in `MenuConfig.cs` and `double-enter.cs`.
* The credits are fine in the game. Add my test to the Dev Log and prepare the commit and the pull request text.

**What the AI produced:**
* The scene `Credits` with the studio, the panel, the text and a Back button, and the script `CreditsScreen.cs`.
* A Credits button in the menu, between Start and Quit.
* The checks file `credits.cs`, with 17 checks.

**Accepted:**
* Deleting the unused emoji pictures of TextMesh Pro and the setting that used them. I agreed to this.
* The picture `panel`, drawn by the script `ArtSource/tiles.py` like the buttons.

**Changed (and why):**
* The Back button did nothing at first. The reference to its settings file was empty, so the AI connected it.
* The new sharpness check looks at each line by itself. Centred lines can start half a font pixel beside each other, and the text was sharp all along.
* The checks for the menu and the sounds know the third button and the new scene.
* A fresh agent reviewed the branch and found no must-fix problem. The AI corrected outdated lines in two documents and in the comments of three code files, and added checks for a double click on the edge of Back and for opening the scene on its own.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I looked at the credits in the game, and everything is fine. The AI looked at photos of the menu and the credits. All eleven checks files passed with a clean Console, 508 checks. After the review, the credits checks ran again from the menu and from the credits scene, and all passed. After the emoji files were deleted, the four affected checks files passed too (137 checks), and nothing in the project points to the deleted files any more.

**Time spent:** About 40 minutes


## 2026-12-29 · Session 63 · Final check before the hand-in (HA04)

**Goal:** Check the finished game on `main` against the homework sheet, also in a real build.

**Model:** Claude Opus 5.6 (Claude Code desktop app)

**Key prompts (summarised):**
* The credits are merged. Start the final check: one real build, the whole game, and the asset log against the files.

**What the AI produced:**
* A macOS build with all 9 scenes, without errors or warnings. It is in `Builds/`, which Git ignores.
* A comparison of the project with the list "Before you submit" of the homework sheet.

**Accepted:**
* Nothing had to be changed in the game.

**Changed (and why):**
* The build left an entry of the Input System in the project settings. The AI saved the settings again through Unity, so nothing changed in Git.

**Rejected (and why):**
* Nothing.

**How I verified it:**
I played the game from the menu to the Ending, and everything is fine. The AI ran all eleven checks files on `main`: 509 of 509 checks pass with a clean Console. In the build it opened the menu, the credits and Room 1, walked with the keys and lost one HP drop. Every file in `Art` and `Audio` is covered by the asset log, all originals are in `ArtSource/`, and the import settings match the style guide.

**Time spent:** About 25 minutes
