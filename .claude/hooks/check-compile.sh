#!/bin/bash
# PostToolUse hook (Edit|Write): after an edit to a C# file in Assets/, recompiles in the
# open Editor. Exit 0 = it compiles, exit 2 = errors for the agent, exit 1 = a note for the developer.
project="${CLAUDE_PROJECT_DIR:-$(cd "$(dirname "$0")/../.." && pwd)}"
. "$(dirname "$0")/compile.sh"
file="$(jq -r '.tool_input.file_path // empty')" || exit 1

case "$file" in
  "$project"/Assets/*.cs) ;;
  *) exit 0 ;;
esac

errors="$(compile "$project")"
case $? in
  0) exit 0 ;;
  2) echo "Your edit to $(basename "$file") doesn't compile. Fix these errors before anything else:" >&2
     echo "$errors" >&2
     exit 2 ;;
esac
echo "check-compile: the Unity Editor did not answer, so $(basename "$file") was not compiled. Is this project open?" >&2
exit 1
