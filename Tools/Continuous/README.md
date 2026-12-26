# Continuous player test

The 30-minute test ran on a native Unity macOS player with the original handling and road, continuous practice enabled and an instrumented driver. The six-minute comparison used the new handling, scoring and logging turnout. The three-minute run also used a quicker river entry and the final art. The tests overlapped in wall time. The Windows build was created during the original run.

The driver supplies analog controls before the production 180 Hz integration loop. It steers toward waypoints and can brake into reverse. It never writes car state, changes the timestep or calls restart. Completion requires both stopwatch duration and physical step count. The first run used the original pilot, captures every three seconds after the first second then every 23 seconds after 100 seconds, and a restart counter inline in Drive. The current harness uses a partial method for the same counter and more frequent captures. All test hooks compile away in release.

## Inspect the saved runs

Extract Evidence/Continuous/Telemetry.zip into an empty directory and run the following from the project root, replacing DATA with that directory.

```sh
python3 Tools/Continuous/check.py DATA/continuous DATA/verify DATA/forest
python3 Tools/Continuous/analyze.py DATA/continuous/drive.csv
python3 Tools/Continuous/entries.py DATA/verify/drive.csv
```

Slip is in degrees relative to the velocity vector. Drift time counts 15–65 degrees above 5 m/s, weighted by physics steps. The score uses a separate quality curve. A lap is a complete waypoint circuit. The last row of Laps.txt includes a partial lap. The peak slip measurement covers 1.2 physics seconds from a handbrake pull. Wall intervals use the stopwatch because Unity unscaled delta time diverged under background throttling. The longest interval was 16.009 seconds. No frames were skipped in the log. This is not a standalone performance benchmark.

## Repeat on a Mac

Use a disposable project checkout with the Unity editor closed. Set UNITY to the installed Unity 6000.3.29f1 executable. Keep the player focused and avoid simultaneous builds for clean timing. Use the included Pilot.txt for the revised summit. Apply RiverPilot.patch or OriginalPilot.patch to the copied Pilot.cs before building to change the driving inputs. The original course and handling predate the revised turnout.

```sh
cp Tools/Continuous/Pilot.txt Assets/Drive/Pilot.cs
cp Tools/Continuous/Replay.txt Assets/Drive/Replay.cs
cp Tools/Continuous/Measure.txt Assets/Editor/Measure.cs
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/measure.log"
app=Builds/Revised/Session.app
plutil -replace CFBundleIdentifier -string com.svitworks.sideways.qa "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
echo 1800 > "$SIDEWAYS_TEST/time"
"$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
python3 Tools/Continuous/check.py "$SIDEWAYS_TEST"
```

The raw samples and camera frames stay in SIDEWAYS_TEST. Keep the copied scripts out of release builds. The report generator expects extracted runs under Builds/QA in the same three subdirectories as the archive.
