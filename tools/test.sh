#!/usr/bin/env bash
# Runs the play mode test suite in batch mode and prints a compact verdict.
#
#   tools/test.sh                      # whole suite
#   tools/test.sh CombatTests          # only tests whose full name matches (Unity -testFilter, regex, `|` = or)
#
# Exit code 0 only if the scripts compiled, the result XML exists and parses, and no test failed.
# Logs and the NUnit XML go to $ZF_TEST_OUT (default: $TMPDIR/zf-tests/<project folder>).
# Batch mode cannot open a project that a Unity editor has open; close it or use another worktree.
set -uo pipefail

project="$(cd "$(dirname "$0")/.." && pwd)"
version="$(sed -n 's/^m_EditorVersion: //p' "$project/ProjectSettings/ProjectVersion.txt")"
unity="${UNITY:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity}"
out="${ZF_TEST_OUT:-${TMPDIR:-/tmp}/zf-tests/$(basename "$project")}"
results="$out/results.xml"
log="$out/unity.log"

if [[ ! -x "$unity" ]]; then
    echo "FAIL: Unity $version not found at $unity (set UNITY to override)"
    exit 2
fi

if ps -axo args | grep -iqE -- "-projectpath $project( |$)"; then
    echo "FAIL: another Unity process has $project open"
    exit 2
fi

mkdir -p "$out"
rm -f "$results" "$log"
dirty_before="$(git -C "$project" status --porcelain --untracked-files=no)"

args=(-batchmode -projectPath "$project" -runTests -testPlatform PlayMode -testResults "$results" -logFile "$log")
[[ $# -gt 0 ]] && args+=(-testFilter "$1")

echo "Running play mode tests${1:+ matching '$1'} (log: $log)"
start=$(date +%s)
# Never pass -quit with -runTests: Unity would exit before the tests run.
"$unity" "${args[@]}" >/dev/null 2>&1
unity_exit=$?
echo "Unity exited with $unity_exit after $(( $(date +%s) - start ))s"

status=0
if grep -qE "error CS[0-9]+" "$log" 2>/dev/null; then
    echo "FAIL: compile errors:"
    grep -oE "[^ ]*\([0-9]+,[0-9]+\): error CS[0-9]+: .*" "$log" | sort -u | head -20
    status=1
fi

python3 "$project/tools/test-summary.py" "$results" || status=1

dirty_after="$(git -C "$project" status --porcelain --untracked-files=no)"
if [[ "$dirty_after" != "$dirty_before" ]]; then
    echo
    echo "WARNING: the run modified tracked files (play mode side effects; restore with git checkout -- <path> unless intended):"
    diff <(echo "$dirty_before") <(echo "$dirty_after") | sed -n 's/^> /  /p'
fi

[[ $status -eq 0 ]] && echo "PASS" || echo "FAIL"
exit $status
