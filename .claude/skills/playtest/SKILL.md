---
name: playtest
description: Check a feature in Play Mode with simulated keys and measured numbers, through the Unity CLI. Use when the developer asks to playtest, test in Play Mode, check the acceptance criteria, or check that older features still work.
argument-hint: "[spec name, or: core-loop]"
allowed-tools: Read, Glob, Grep, Bash(unity status *), Bash(bash .claude/skills/playtest/run.sh *)
---

# Playtest a feature in Play Mode

Feature to test: $ARGUMENTS

Files next to this one:
- `run.sh`: restarts Play Mode, focuses the Game view, runs one checks file and prints the results.
- `driver.cs`: the helpers a checks file can use (keys, waiting, finding components, `Check`). Read it before you write checks.
- `checks/core-loop.cs`: the whole game from the menu to the Ending. Use it as the example.
- `checks/<spec name>.cs`: the checks for one spec. They stay in the repo, so a later session can run them again.

## Steps

1. Run `unity status`. This project must show as "ready" on 6000.3.29f1. If it doesn't, stop and say so.
2. Read `Docs/Specs/<feature>.md`. The numbers to test come from the spec, not from the code.
3. If `checks/<spec name>.cs` doesn't exist, write it: one `Check` for each acceptance criterion and edge case that keys and numbers can test, named after the criterion ("C4 ...").
4. Run `bash .claude/skills/playtest/run.sh <checks name> <scene name>`.
5. If a check fails, find out whether the game or the check is wrong before you change anything. Say which one it was.
6. Run `core-loop` from `MainMenu` too, and the checks of every older spec whose code or scene changed.
7. Report a table: criterion, expected, measured, pass or fail. Paste the last lines of the output. List every criterion you could not test this way (how it looks, how it feels), so I can test it by hand.

## Don't

- Don't change game code, scenes or configs to make a check pass. Only write files in `checks/`.
- Don't change a spec's number or widen a tolerance to turn a red check green.
- Don't say "all passed" without the output of `run.sh`.
- Don't say that I tested something. Say that you did.
