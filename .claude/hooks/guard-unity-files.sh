#!/bin/bash
# PreToolUse hook (Edit|Write): blocks text edits to Unity scenes, prefabs and assets.
# Claude Code sends the tool call as JSON on stdin. Exit 0 = carry on, exit 2 = block.
# It doesn't see shell commands: CLAUDE.md still forbids sed and friends on these files.
file="$(jq -r '.tool_input.file_path // empty')" || exit 1

case "$(printf '%s' "$file" | tr '[:upper:]' '[:lower:]')" in
  *.unity|*.prefab|*.asset)
    echo "Blocked by a project hook: $(basename "$file") is a Unity scene, prefab or asset file. Don't edit it as text. Use Unity CLI commands (unity command ...), so the open Editor makes the change." >&2
    exit 2 ;;
esac
exit 0
