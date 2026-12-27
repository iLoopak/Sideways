# Riverside traffic QA

Run in a disposable checkout with the installed Unity 6000.3.29f1 Mac editor. Use a fresh test-only application identifier for each session. The checks seed legacy record and unlock fixtures. Never ship this harness or launch it under the production identifier.

```sh
for f in Replay RoadChecks; do cp Tools/Traffic/$f.txt Assets/Drive/$f.cs; done
cp Tools/Traffic/Measure.txt Assets/Editor/Measure.cs
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/measure.log"
app=Builds/Street/Session.app
plutil -replace CFBundleIdentifier -string "com.svitworks.sideways.test$(date +%s)" "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
# For footage, create an empty file named film in this directory before launch.
"$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
grep -E '^(PASS|FAIL|INCIDENT|RESULT)' "$SIDEWAYS_TEST/player.log"
```

Run once for film and once without film. Supply both output folders to `python3 Tools/Traffic/check.py` to compare all fields except stopwatch timestamps. The frame profiler discards the first 100 frames of each drive and five frames on either side of screenshot requests. The film pass pauses simulation briefly to render matching mesh comparisons. Those inspection frames are excluded from the movie. Run `bash Tools/Traffic/encode.sh "$FILM_FOLDER"` with the production Mac build, .NET 8 and ffmpeg installed.

Use the [scene harness](../Scene/README.md) separately for the 5,401-state replay against 0881303. Use the normal [handling tests](../Fleet/README.md) for both Vela tunes. The traffic implementation is inactive in those sessions. All test files are kept outside the production Assets directory.
