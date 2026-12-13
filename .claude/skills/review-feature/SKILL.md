---
name: review-feature
description: Review a feature branch against its spec and plan, without changing anything. Use when the developer wants a review of the code, the diff or the branch before a pull request.
argument-hint: "[feature name]"
disallowed-tools: Edit, Write, NotebookEdit
---

# Review one feature branch

Feature: $ARGUMENTS

Best in a new session: the session that wrote the code defends it. You only read and report.

## Steps

1. Read `Docs/Specs/<feature>.md` and `Docs/Plans/<feature>.md`. If the branch has no spec (docs or tools only), review it against what I asked for.
2. Get the whole change: `git diff main` (committed and uncommitted), and `git status --short` for new files. Read new files in full.
3. Go through the diff **risk first**: what loses progress, kills the player unfairly or stops a scene from loading comes before names and comments.
4. Use the checklist below. For each problem, describe the exact situation where it goes wrong.
5. Check your own findings. Open the line again and try to prove yourself wrong. Drop what you can't support.
6. Run the playtest script for this feature and the core loop: `bash .claude/skills/playtest/run.sh <checks name> <scene name>`. Use your own results, not the ones in the build report. No checks file for the feature? Report that as a finding and don't write one. No spec? Run only the core loop.
7. Report.

## Checklist

**Correct**
- Every acceptance criterion and edge case in the spec is met. Name the lines that do it.
- Two things in the same frame, at exactly 0 or the maximum, during the death freeze, after a room reload.
- Events are unsubscribed in `OnDisable`. Inspector references are set in the scene, not only in the code.

**In scope**
- Every changed file is in the plan. Anything extra is a finding, even when it's good. The spec, the plan, the Dev Log and the feature's file in `checks/` are expected.

**Our rules** (`CLAUDE.md`)
- HP changes only in `Health`. Game code never references UI. Numbers live in configs.
- No `Find*`, singletons, tags or names. `linearVelocity`, not `velocity`. Input System only.

**Fast**
- Nothing in `Update` or `FixedUpdate` that allocates, searches the scene or calls `GetComponent` every frame.

**Safe**
- No keys, passwords or personal paths in the repo. New hooks, scripts and packages: say what each one can do.

**Maintainable**
- One job per script, names like the ones around it, and I could explain it.

## Report

- **Verdict:** ready for a pull request, or not yet.
- **Must fix**, then **Should fix**: `file:line`, what goes wrong and when, and the smallest fix.
- **Criteria table:** criterion, met or not, how you know.
- **Not checked:** what I need to look at or play myself.

## Don't

- Don't change any file. I decide what gets fixed.
- Don't invent findings to look thorough. "No problems found" is a fine result.
- Don't report a matter of taste as a problem.
