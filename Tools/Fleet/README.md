# Fleet verification

Start from the repository root with Unity 6000.3.29f1, the Mac module and .NET 8. The handling and audio projects reference the built macOS Unity assemblies. Use a disposable checkout for QA builds. The native harness writes records and exercises invalid keys. Always sign it with a new test-only identifier before launch.

## Flat pad

```sh
dotnet build Tools/Handling --disable-build-servers -p:NuGetAudit=false
dotnet Tools/Handling/bin/Debug/net8.0/Handling.dll > Evidence/Fleet/Handling.txt
diff Evidence/Wave/Handling.txt Evidence/Fleet/Handling.txt
dotnet Tools/Handling/bin/Debug/net8.0/Handling.dll fleet > Evidence/Fleet/Measures.csv
```

The fleet argument also writes the steering reversal traces to Evidence/Fleet/Inputs.csv. Both modes compile the actual motor. The independent long runs are 324,000 physics steps per model. The garage uses analytical ratings computed from the same immutable specs. See the [test report](../../Evidence/Fleet/Report.md) for definitions.

## Native garage and route session

```sh
for f in Pilot Replay; do cp Tools/Fleet/$f.txt Assets/Drive/$f.cs; done
cp Tools/Fleet/Measure.txt Assets/Editor/Measure.cs
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/measure.log"
app=Builds/Fleet/Session.app
plutil -replace CFBundleIdentifier -string "com.svitworks.sideways.test$(date +%s)" "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
# For footage, touch "$SIDEWAYS_TEST/film" before launch.
"$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
grep -E '^(BOOT|PASS|FAIL|ROUTE|RESULT)' "$SIDEWAYS_TEST/player.log"
```

A default session uses VSync with four gameplay stills per car. Run `python3 Tools/Fleet/summary.py "$SIDEWAYS_TEST"` for pacing. For a film session use a fresh bundle ID and output folder, then run `bash Tools/Fleet/encode.sh "$SIDEWAYS_TEST"`. Film mode disables VSync and saves every other frame for 14 seconds per car. Use a new directory containing an empty file named restore with the **same** identifier for a separate relaunch check. A matrix file runs the 20 startup simulations only.

The ROUTE columns are stable model ID, mode, carousel steering, carousel power, elapsed seconds, points, links, sectors, peak contact speed, timeout, final x and z. Pilot steers under feedback and has model-specific pedal inputs. Session sends virtual keyboard or gamepad state for menu and shortcut input. Drive takes pilot commands only while the automated route is active. The check for Summit and event separation uses synthetic event points after all drives.

For the matched 5,401-state test, use the [scene harness](../Scene/README.md) in a separate clean checkout. Compare route.csv with the archived Wave 5 yards run by extracting both directories with their screenshots, or use the CSVs in Evidence/Fleet/Telemetry.zip for the state comparison. The comparator needs the still filenames to exclude capture intervals in the timing figures. Remove all temporary QA sources before release.

Run `python3 Tools/Fleet/geometry.py` to compare the exported geometry with the runtime axle locations and disc dimensions.
