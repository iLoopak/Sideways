#!/bin/bash
set -eu
app=Builds/OpenRoadsQA/Session.app
out="$PWD/Builds/QA/$1"
mkdir -p "$out"
echo "$2" > "$out/fixture"
echo "${7:-runa}" > "$out/car"
if test -n "${8:-}";then echo "$8" > "$out/sky";fi
for f in ${3:-}; do touch "$out/$f";done
/usr/libexec/PlistBuddy -c "Set :CFBundleIdentifier com.svitworks.sideways.${4:-$1}" "$app/Contents/Info.plist"
codesign --force --deep --sign - "$app"
SIDEWAYS_TEST="$out" "$app/Contents/MacOS/Sideways" ${OPEN_PLAYER_FLAGS:-} -screen-fullscreen 0 -screen-width "${5:-1280}" -screen-height "${6:-800}" -logFile "$PWD/Logs/$1.log" > "$out/console" 2>&1
grep -E 'FAIL|Exception|^PASS|^COST|^RUN|No impact' "Logs/$1.log"|tail -4
