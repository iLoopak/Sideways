# Native shell verification

Use a disposable source checkout. The UI tests inject virtual Input System events and set test-only preferences. Use a unique CFBundleIdentifier, separate from the release. Only the invalid-ID test and legacy compatibility fixtures deliberately seed save data.

```sh
cp Tools/Shell/Replay.txt Assets/Drive/Replay.cs
cp Tools/Shell/Measure.txt Assets/Editor/Measure.cs
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/measure.log"
app=Builds/Shell/Session.app
plutil -replace CFBundleIdentifier -string "com.svitworks.sideways.test$(date +%s)" "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
"$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
grep -E '^(PASS|FAIL|RESTORED)' "$SIDEWAYS_TEST/player.log"
```

With the same bundle identifier, relaunch in a fresh output directory with an empty file named `resume`. This checks the saved car, route and settings then writes invalid IDs. Launch once more in another folder with a `fallback` file to check safe defaults. Each new complete run requires a fresh identifier. Repeat at 1280 × 720 and 960 × 600. Name the capture folders Builds/QA/shellFull, shellWide and shellSmall for screens.sh.

A `film` marker records every second rendered frame from launch through the return home. Use `bash Tools/Shell/encode.sh "$SIDEWAYS_TEST"` for the continuous 30 fps silent video. The `scout` marker steps through the twenty candidate camera compositions for visual inspection.

Use separate clean checkouts for [traffic](../Traffic/README.md) and [legacy route](../Scene/README.md) tests. Keep all test scripts outside Assets when building production players. The wordmark is original vector lettering rasterized with `node Tools/Shell/lettering.mjs`. Font binaries and license texts are in Assets/Resources/Type.
