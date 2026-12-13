---
name: plan-feature
description: Design and plan one feature before any code is written. Interviews the developer, writes the spec in Docs/Specs/ and a task plan in Docs/Plans/. Use when the developer wants to plan, design or spec a feature.
argument-hint: "[feature name]"
---

# Plan one feature

Feature: $ARGUMENTS

## Steps

1. **Read.** `Docs/HLD.md`, `Docs/Backlog.md`, the feature's spec if it has one, every older spec it touches, and the scripts it will change. Check that the feature is in the Backlog and in the current scope in `CLAUDE.md`. If it isn't, say so and stop.
2. **Ask.** Wait for my answer each time.
   - No spec yet: interview me one question at a time, with lettered options, your recommendation and the reason.
   - There is a spec: list the decisions it leaves open, five at most.
3. **Check the numbers.** Work out from the real config values whether the design is possible (a jump is 3.5 high, the player runs at 7, the brush reaches 1.5). Tell me when an answer of mine doesn't work, and why.
4. **Write the spec** to `Docs/Specs/<feature>.md` from `Docs/Specs/SPEC-template.md`, with a Decisions table like the older specs. Every criterion is a starting state, one action and what I see, with a number.
5. **Write the plan** to `Docs/Plans/<feature>.md` from [plan-template.md](plan-template.md). Small tasks in build order. Each one has a check and leaves the game playable.
6. **Finish.** Show me the Decisions table and the task list, and ask me to approve or change them. Then name the branch to create (`task/<feature>`) and tell me to run `/implement-feature <feature>`. It can run in this session.

## Rules of this game

- Every gameplay number gets a field in a config in `Assets/_Game/Config/`. The spec names the config and the field.
- Every fight must stay hard but fair. For anything that hurts the player, the spec says how the player can avoid it.

## Don't

- Don't write or change code, scenes, prefabs, configs or settings. Only the spec and the plan.
- Don't decide a design question yourself. Ask.
- Don't ask more than five questions about a spec that already exists.
- Don't plan two features at once. If it needs more than about six tasks, suggest how to split it.
