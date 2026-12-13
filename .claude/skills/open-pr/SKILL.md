---
name: open-pr
description: Prepare the pull request for a reviewed task branch. Checks the branch and writes the title and description for the developer to paste on GitHub. Use when the developer wants to open or prepare a pull request.
argument-hint: "[feature name]"
disable-model-invocation: true
---

# Prepare a pull request

Feature: $ARGUMENTS

## Steps

1. Check the branch, and stop if one of these isn't true:
   - It's a `task/` branch, not `main`.
   - `git status` is clean: I committed everything.
   - After `git fetch`, the branch isn't behind `origin/main`, and every commit is pushed.
   - `/review-feature` ran on it and no "Must fix" is open. Ask me if you can't tell.
2. Read `git log origin/main..HEAD` and `git diff origin/main...HEAD --stat`. Describe what the diff shows, not what the plan promised.
3. Write the title and the description from [pr-template.md](pr-template.md). Keep it to one screen.
4. Give me the text in one code block, and the link to open the pull request: `https://github.com/MouhamdT/painter-journey/compare/main...<branch>?expand=1`.
5. Remind me to read the "Files changed" tab before I merge, then to switch back to `main` and pull.

## Don't

- Don't commit, push, open, approve or merge anything. I do that.
- Don't add checkboxes or a "Generated with Claude Code" line.
