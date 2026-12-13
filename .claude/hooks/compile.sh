# Shared by check-compile.sh and run-tests.sh. Not a hook itself.
# compile <project>: recompiles in the open Editor and prints the compile errors.
# Returns 0 = compiles, 2 = compile errors, 1 = the Editor did not answer.
compile() {
  local result errors
  # "unity recompile" waits until compiling is finished, then lists the errors.
  result="$(unity recompile "$1" --format json --timeout 100 2>/dev/null)"
  [ "$(printf '%s' "$result" | jq -r '.success' 2>/dev/null)" = "true" ] && return 0

  errors="$(printf '%s' "$result" | jq -r '.data.errors[]?.raw' 2>/dev/null)"
  # Broken and unchanged since the last try: Unity doesn't compile again, so ask for the last
  # compile's errors. (The Console also keeps old errors that are already fixed.)
  if [ -z "$errors" ] && printf '%s' "$result" | grep -q "still have compile errors"; then
    errors="$(unity command --project-path "$1" script recompile_status --result-only 2>/dev/null | grep -oE 'Assets/[^"]*error CS[0-9]+: [^"\\]*' | sort -u)"
    [ -n "$errors" ] || errors="Scripts still have compile errors. Read them with: unity command script recompile_status"
  fi
  [ -n "$errors" ] || return 1
  echo "$errors"
  return 2
}
