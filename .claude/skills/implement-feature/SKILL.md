---
name: implement-feature
description: Build one planned feature from its approved spec and plan, task by task, or fix a bug or chosen review findings on a task branch. Use when the developer wants to implement or build a planned feature, or to fix something.
argument-hint: "[feature name, or: fix <what is wrong>]"
---

# Implement one planned feature

Feature: $ARGUMENTS

## Before you start

Stop and tell me if one of these isn't true:
- `Docs/Specs/<feature>.md` and `Docs/Plans/<feature>.md` both exist. If not, I need `/plan-feature` first. A fix doesn't need them: see "Fixing something".
- The branch is `task/<feature>`, not `main`. If not, give me the branch name to create.
- `git status` is clean, apart from this feature's spec and plan.
- `unity status` shows this project as "ready" on 6000.3.29f1.

## Steps

Do the plan's tasks in order. For each task:
1. Say which task you're starting and which files it may change.
2. Read those files, then make the smallest change that meets the task.
3. Recompile with `unity recompile` and fix every error before you go on.
4. Run the task's check and show me the result.
5. Stop. Give me the changed files and a one-line summary, so I can review and commit this task. Go on when I say so.

After the last task:
1. Run `/playtest <feature>`, then the core loop and the older checks the plan lists under Risks.
2. If the build had to differ from the spec, tell me and update the spec in the same change.
3. Add the session's entry to `Docs/DevLog.md` in the format of the older entries. Summarise my key prompts in clear, professional English under "Key prompts (summarised)" instead of copying my chat messages. Keep the entry short and plain. Under "How I verified it", write only what you checked and say that the AI checked it. I add my own check.
4. Report as `CLAUDE.md` says under "When you finish a task". Ask me to commit what's left (the checks file, the spec, the Dev Log), then to run `/review-feature <feature>` in a new session.

## Fixing something

For a bug, or for the review findings I chose:
1. Write down the steps, what should happen (from the spec) and what happens.
2. Write a playtest check or a test that fails because of it, and show me the failure. If keys and numbers can't show it, say how you will check it instead.
3. Make the smallest fix. Then run that check and the core loop.
4. Stop, so I can review and commit the check and its fix together. Then `/review-feature` again.

## Don't

- Don't change a file the task doesn't list. If you need one, ask first. The spec, the plan, the Dev Log and this feature's file in `checks/` are always allowed.
- Don't add anything the spec doesn't ask for. List ideas at the end.
- Don't answer a question the spec leaves open. Ask me, then add my answer to the spec.
- Don't change a test or a playtest check to make it pass.
- Don't commit, push, or start the next task without my OK.
- Two failed fixes for the same problem: stop, write down what you learned, and suggest a new session.
