# Native mastery checks

In a disposable copy with the macOS module installed, set UNITY to the Unity 6000.3.29f1 executable. Use a fresh QA bundle ID for clean unlock tests. Keep that ID for the persistence check. Run from the repository root.

```sh
for f in Pilot Replay WaveChecks; do cp Tools/Wave/$f.txt Assets/Drive/$f.cs; done
cp Tools/Wave/Measure.txt Assets/Editor/Measure.cs
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/measure.log"
app=Builds/Wave/Session.app
plutil -replace CFBundleIdentifier -string com.svitworks.sideways.localtest "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
# For the video test create an empty file named film in this folder before launch.
"$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
grep -E '^(PASS|Key |Native entry|FINISH|Calibration)' "$SIDEWAYS_TEST/player.log"
python3 Tools/Wave/check.py "$SIDEWAYS_TEST"
```

The runner queues keyboard state through Unity Input System for entry and retry. Pilot supplies steering and pedal commands to the game loop. There are three normal motor steps per captured frame. The startup checks exercise synthetic edge cases and run a no-handbrake calibration using the same motor and valley. The default sequence uses 7, 5, 6, 8. The film sequence uses 6, R, then coasts for 26 frames before accelerating to make the ghost visible. For a short school entry smoke test use a file named school instead. Keep these QA sources out of production Assets.

For a film run, use the macOS player assemblies at Builds/Mac and the .NET 8 SDK. The mixer uses the game sound callback against telemetry. Results screens are silent.

```sh
dotnet build Tools/Wave/Mix -p:NuGetAudit=false
dotnet Tools/Wave/Mix/bin/Debug/net8.0/Mix.dll "$SIDEWAYS_TEST/drive.csv" "$SIDEWAYS_TEST/mix.raw"
ffmpeg -framerate 30 -start_number 1 -i "$SIDEWAYS_TEST/v%04d.jpg" -f f32le -ar 48000 -ac 1 -i "$SIDEWAYS_TEST/mix.raw" -c:v libx264 -preset fast -b:v 7200k -pix_fmt yuv420p -c:a aac -b:a 160k -af 'afade=t=in:d=0.1,apad' -shortest -movflags +faststart Rhythm.mp4
```
