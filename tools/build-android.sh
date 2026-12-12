#!/usr/bin/env bash
# Builds the Android APK (IL2CPP, ARM64, debug-signed) in batch mode and prints a compact verdict.
#
#   tools/build-android.sh                  # release player
#   tools/build-android.sh --development    # development player (profiler, script debugging)
#   tools/build-android.sh --install        # then install it on the one device or emulator adb sees
#
# Exit code 0 only if the scripts compiled and the APK was built (and, with --install, installed).
# The APK goes to $ZF_APK (default: <project>/Builds/Android/zf.apk, git-ignored), the log next to it.
# The first build switches the project's Library to Android, which reimports assets; switching back happens on the
# next desktop build or a -buildTarget StandaloneOSX run. Batch mode cannot open a project a Unity editor has open.
set -uo pipefail

project="$(cd "$(dirname "$0")/.." && pwd)"
version="$(sed -n 's/^m_EditorVersion: //p' "$project/ProjectSettings/ProjectVersion.txt")"
unity="${UNITY:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity}"
apk="${ZF_APK:-$project/Builds/Android/zf.apk}"
log="$(dirname "$apk")/build.log"
adb="${ADB:-$(command -v adb || echo "$HOME/Library/Android/sdk/platform-tools/adb")}"

development=0
install=0
for arg in "$@"; do
    case "$arg" in
        --development) development=1 ;;
        --install) install=1 ;;
        *) echo "Unknown argument: $arg"; exit 2 ;;
    esac
done

if [[ ! -x "$unity" ]]; then
    echo "FAIL: Unity $version not found at $unity (set UNITY to override)"
    exit 2
fi

if ps -axo args | grep -iqE -- "-projectpath $project( |$)"; then
    echo "FAIL: another Unity process has $project open"
    exit 2
fi

mkdir -p "$(dirname "$apk")"
rm -f "$apk" "$log"
dirty_before="$(git -C "$project" status --porcelain --untracked-files=no)"

args=(-batchmode -quit -projectPath "$project" -buildTarget Android -logFile "$log"
      -executeMethod _ProjectGama.Scripts.Editor.AndroidBuild.BuildFromCommandLine -apkPath "$apk")
[[ $development -eq 1 ]] && args+=(-zfDevelopment)

echo "Building the Android APK$([[ $development -eq 1 ]] && echo " (development)") (log: $log)"
start=$(date +%s)
"$unity" "${args[@]}" >/dev/null 2>&1
unity_exit=$?
echo "Unity exited with $unity_exit after $(( $(date +%s) - start ))s"

status=0
if grep -qE "error CS[0-9]+" "$log" 2>/dev/null; then
    echo "FAIL: compile errors:"
    grep -oE "[^ ]*\([0-9]+,[0-9]+\): error CS[0-9]+: .*" "$log" | sort -u | head -20
    status=1
fi

if [[ $unity_exit -ne 0 || ! -f "$apk" ]] || ! grep -q "AndroidBuild: SUCCEEDED" "$log"; then
    echo "FAIL: no APK built. Errors from the log:"
    grep -E "AndroidBuild: FAILED|^Error|BuildFailedException|FAILURE:|What went wrong|Exception:" "$log" | sort -u | head -20
    status=1
else
    echo "APK: $apk ($(du -h "$apk" | cut -f1))"
fi

dirty_after="$(git -C "$project" status --porcelain --untracked-files=no)"
if [[ "$dirty_after" != "$dirty_before" ]]; then
    echo
    echo "WARNING: the build modified tracked files (commit them if the Android settings changed on purpose):"
    diff <(echo "$dirty_before") <(echo "$dirty_after") | sed -n 's/^> /  /p'
fi

if [[ $status -eq 0 && $install -eq 1 ]]; then
    echo "Installing with $adb"
    if ! "$adb" install -r "$apk"; then
        echo "FAIL: adb install failed (is exactly one device attached? adb devices)"
        status=1
    fi
fi

[[ $status -eq 0 ]] && echo "PASS" || echo "FAIL"
exit $status
