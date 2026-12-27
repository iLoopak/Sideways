# Endurance validation

Use a disposable source checkout with Unity 6000.3.29f1 on Mac. This installs test-only input hooks, so use the clean checkout for shipping.

```sh
python3 Tools/Endurance/prepare.py
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/endurance.log"
app=Builds/Endurance/Session.app
plutil -replace CFBundleIdentifier -string com.svitworks.sideways.riverendurance "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
echo 1800 > "$SIDEWAYS_TEST/time"
caffeinate -di "$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
python3 Tools/Endurance/analyze.py "$SIDEWAYS_TEST"
```

The driver steers through the yards, riverside, pass and turnaround. It requests normal controls every three 180 Hz steps and never sets position, speed, time scale or damage. The native player integrates elapsed frame time. Input fields sampled at the beginning of each render frame describe the preceding command. Every frame logs the stopwatch, physics and traffic counters, pilot progress, damage, mesh status and traffic. The run ends when both the stopwatch and physics counters reach 30 minutes. Use progress.py with the same folder to check a live run. Setting time to zero invokes only an accelerated controller preflight and cannot generate a validated run.

For impact timing use the [traffic harness](../Traffic/README.md) in separate clean checkouts of c3e73ca and this revision. Run three fresh timing sessions on each build at 1280 × 800. Pass the six output folders in order to compare.py. It requires identical driving and scoring fields including the position of the lead car. The contact frame is the first elapsed interval containing an increment of the incident counter. Check the maximum through the following 12 frames to detect delayed mesh uploads. Use the [scene comparison](../Scene/README.md) for traffic-disabled parity.
