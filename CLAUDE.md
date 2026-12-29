# The Painter's Journey: notes for the agent

## Project
- Unity 6.3 LTS (6000.3.29f1), Universal 2D template, input: Input System only (activeInputHandler 1, so the old Input Manager is off).
- Solo student project. The agent writes all the code; I review it, test it in Play Mode and commit it.
- Unity 6000.6.6f1 is also installed on this Mac, for another course. Always use 6000.3.29f1 for this project.
- Design: Docs/HLD.md. Backlog: Docs/Backlog.md. Feature specs: Docs/Specs/ (new specs start from Docs/Specs/SPEC-template.md). Task plans: Docs/Plans/. Dev Log: Docs/DevLog.md. Art style and prompts: Docs/ArtStyle.md. Asset log: Docs/AssetLog.md.
- Done in HA02: main menu, one room with both enemy types, the painting screen and the ending. Done in HA03: all 4 rooms and the first boss.
- Current scope, HA04: the real look and sound of the whole game, as planned in Docs/ArtStyle.md. No new gameplay.

## Workflow
Every feature goes through these four steps, in this order. One feature, one branch, one pull request.

| Step | Skill | Result | I decide |
|---|---|---|---|
| 1. Plan | /plan-feature <feature> | Docs/Specs/<feature>.md and Docs/Plans/<feature>.md | I answer the design questions and approve the spec and the plan |
| 2. Implement | /implement-feature <feature> | One task at a time on the branch task/<feature>, each one checked | I review and commit each task |
| 3. Review | /review-feature <feature> | Findings, must-fix first. It changes nothing | I choose what gets fixed |
| 4. Pull request | /open-pr <feature> | A title and description to paste on GitHub | I read the diff and merge |

- Planning and building can share one session. The review always runs in a fresh subagent or a new session, so the code is never reviewed by the chat that wrote it. The files carry the decisions, not the chat.
- /playtest <feature> checks a feature in Play Mode. Steps 2 and 3 both use it. Its checks stay in .claude/skills/playtest/checks/.
- Never build on main.
- Fixes also go through /implement-feature: the review findings I choose, on the same branch, or a bug, on its own branch task/<bug>. First a check that fails because of the problem, then the fix, then my commit, then /review-feature again.
- If a step shows that the spec is wrong, change the spec first, then the code.

## Architecture
- Game code lives in Assets/_Game/Scripts/<Area>/ with the namespace PainterJourney.<Area> (Player, Enemies, Rooms, UI, Core).
- Every gameplay number (speed, jump force, damage, HP, enemy stats) lives in a ScriptableObject config in Assets/_Game/Config/. No tuning numbers in [SerializeField] fields on MonoBehaviours.
- Health.cs is the only place HP changes: TakeDamage(int) and Heal(int). The player and the enemies both use it.
- Game code never references UI. UI listens to events such as Health.Changed.
- Sounds: call Play(Sound.X) on the SoundConfig from the Inspector. Files, volumes and random pitch are in that asset. The prefab Sound is in every scene, and the first one plays everything.
- One scene per screen: MainMenu, Room01, Room02, Room03, Room04, BossRoom, PaintingReveal, Ending, Credits, all in Assets/_Game/Scenes/ and in the build list in that order.
- Input goes through Assets/Settings/InputSystem_Actions.inputactions, with actions for Move (A/D), Jump (W), Attack (Space or J), Continue (Space, on the painting screen) and Pause (Esc). Pause is only a binding in HA02: no pause menu yet.

## Conventions
- Recognise the player by its component: TryGetComponent<PlayerController>(). Never by tag or name.
- No singletons and no FindFirstObjectByType or other Find* calls at runtime. Get references from the Inspector or from the collision.
- Add the SpriteRenderer before the Collider2D, so the collider gets the sprite's size.
- Assets/Scenes/SampleScene.unity is from the template. Don't build on it.

## Assets
- Read Docs/ArtStyle.md before you write a prompt or make an asset. Generate only what its asset list marks as generate, and make the rest as code.
- Build every prompt from three blocks: the subject, the style block and the right tech block, both copied word for word. Save it under Prompts in Docs/ArtStyle.md and say which reference image to attach.
- I paste the prompt into the tool as it is.
- The original goes untouched into ArtSource/, under its name from the asset list. The game uses a copy in Assets/_Game/Art/ or Assets/_Game/Audio/.
- Check every result against the style guide and the painter (the anchor): size, only palette colours, a really transparent background, readable at game size. Show me both side by side. I decide what stays.
- When a result is wrong, change one thing in the saved prompt and add a prompt note. Raise the style version when the style itself changes.
- Sprites: Sprite (2D and UI), Single, 32 pixels per unit, Point, compression None. Effects: mono .wav, Decompress On Load, ADPCM. Music: .ogg, Streaming, Vorbis.
- Write the line in Docs/AssetLog.md when the asset is made. No line, no asset. Credits that a licence asks for also go on the credits screen.
- Use only tools and packs whose licence lets me publish the game.

## Verified API notes (Unity 6.3)
- Rigidbody2D.linearVelocity, not velocity. linearDamping, not drag.
- Read input with the Input System (UnityEngine.InputSystem). Input.GetAxis compiles but throws at runtime in this project.
- OnTriggerEnter2D needs a Rigidbody2D on one of the two objects.
- Physics runs in 0.02 s steps. A jump height or a timer worked out on paper can be one step off in Play Mode, so measure it in Play Mode and correct it there.
- Before simulating keys in Play Mode, focus the Game view, and restart Play Mode before each test.

## Never do
- Never edit .unity, .prefab or .asset files as text. Scene and asset changes go through Unity CLI commands. No Editor connection? List the steps for me instead.
- Never add features that aren't in the spec or my request. Suggest them at the end instead.
- Never commit, push, or open or merge a pull request. I do that.
- Never open another scene before saving the one you just changed.
- After a Windows build, switch the build target back to macOS.

## When you finish a task
Report: the files you changed, the scene objects and assets you created, how each acceptance criterion is met, and what I should test in Play Mode.
