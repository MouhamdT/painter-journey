#!/bin/bash
# Stop hook: if C# changed since the last commit, compiles and runs the Edit Mode tests before
# the agent may finish. Exit 0 = it may stop, exit 2 = back to work, exit 1 = a note for the developer.
project="${CLAUDE_PROJECT_DIR:-$(cd "$(dirname "$0")/../.." && pwd)}"
. "$(dirname "$0")/compile.sh"

# Already sent back once: let it stop and report, so it can't loop.
[ "$(jq -r '.stop_hook_active')" = "true" ] && exit 0
# No C# changed: nothing to test.
[ -z "$(git -C "$project" status --porcelain --untracked-files=all -- 'Assets/*.cs')" ] && exit 0

errors="$(compile "$project")"
case $? in
  2) echo "The project doesn't compile. Fix these errors, then finish:" >&2
     echo "$errors" >&2
     exit 2 ;;
  1) echo "run-tests: the Unity Editor did not answer, so the tests did not run. Is this project open?" >&2
     exit 1 ;;
esac

output="$(unity command --project-path "$project" test run --mode EditMode 2>&1)" && exit 0
case "$output" in
  *"No EditMode tests found"*)
    echo "run-tests: the project compiles, but it has no Edit Mode tests yet." >&2
    exit 1 ;;
  *[Tt]"ests "[Ff]"ailed"*)
    echo "Edit Mode tests fail. Fix the code, not the tests, then finish:" >&2
    printf '%s\n' "$output" | head -c 3000 >&2
    exit 2 ;;
esac
echo "run-tests: the tests could not run: $(printf '%s' "$output" | head -c 500)" >&2
exit 1
