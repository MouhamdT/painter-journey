#!/bin/bash
# Runs one checks file in Play Mode, in the open Editor of this project.
# Usage: bash .claude/skills/playtest/run.sh <checks name> [scene name] [max seconds]
# Exit 0: every check passed and the Console has no errors or warnings. Exit 1: anything else.
here="$(cd "$(dirname "$0")" && pwd)"
project="$(cd "$here/../../.." && pwd)"
checks="$here/checks/$1.cs"
scene="${2:-Room01}"
max="${3:-120}"
scene_path="Assets/_Game/Scenes/$scene.unity"

# Always name the project: another Unity project may be open at the same time.
U() { unity command --project-path "$project" "$@" 2>/dev/null; }
Eval() { U script eval --result-only "$@" | jq -r . 2>/dev/null; }
Fail() { echo "STOPPED: $1"; exit 1; }

[ -f "$checks" ] || Fail "no checks file at $checks"
[ -f "$project/$scene_path" ] || Fail "no scene at $scene_path"
[ "$(Eval 'return "ok";')" = "ok" ] || Fail "the Unity Editor did not answer. Is this project open, with no dialog waiting?"

WaitPlaying() { for _ in $(seq 1 30); do [ "$(Eval 'return Application.isPlaying.ToString();')" = "$1" ] && return 0; sleep 0.5; done; return 1; }

U editor.playmode stop >/dev/null
WaitPlaying False || Fail "Play Mode did not stop"

# Opening a scene throws away unsaved changes in the current one, so never do that.
dirty="$(Eval 'return UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty.ToString();')"
[ "$dirty" = "False" ] || Fail "the open scene has unsaved changes. Save it first."
Eval "UnityEditor.SceneManagement.EditorSceneManager.OpenScene(\"$scene_path\"); return \"opened\";" >/dev/null

U console clear >/dev/null
U editor.playmode start >/dev/null
WaitPlaying True || Fail "Play Mode did not start. Check for compile errors."

# Start with the Game view in front. driver.cs keeps the keys on if another app comes to the front.
Eval 'var w = UnityEditor.EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor"), false, null, true); w.Focus(); return "focused";' >/dev/null

driver="$(mktemp -d)/driver.cs"
sed -e "/^\/\/CHECKS/{r $checks" -e 'd;}' "$here/driver.cs" > "$driver"
started="$(U script eval --result-only --file "$driver")"
if [ "$started" != '"started"' ]; then
  U editor.playmode stop >/dev/null
  unity command --project-path "$project" script eval --file "$driver" 2>&1 | head -20
  Fail "the checks file does not compile"
fi

get_log='var l = (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("painter_playtest_log"); return l == null ? "" : string.Join("\n", l);'
deadline=$((SECONDS + max))
while [ $SECONDS -lt $deadline ]; do
  sleep 1
  out="$(Eval "$get_log")"
  echo "$out" | grep -qE '^(DONE|ENDED)' && break
done

counts="$(Eval 'var a = new object[] { 0, 0, 0 }; System.Type.GetType("UnityEditor.LogEntries,UnityEditor").GetMethod("GetCountsByType").Invoke(null, a); return a[0] + " errors, " + a[1] + " warnings";')"
U editor.playmode stop >/dev/null
rm -rf "$(dirname "$driver")"

echo "== $1 (from $scene)"
echo "$out"
echo "Passed: $(echo "$out" | grep -c '^PASS')  Failed: $(echo "$out" | grep -c '^FAIL')  Console: $counts"
echo "$out" | grep -q '^DONE' || Fail "the checks did not finish"
echo "$out" | grep -q '^FAIL' && exit 1
echo "$out" | grep -q '^PASS' || Fail "nothing was checked"
[ "$counts" = "0 errors, 0 warnings" ] || exit 1
exit 0
