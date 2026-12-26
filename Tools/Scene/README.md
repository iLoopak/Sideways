# Matched route capture

Use a disposable checkout of this project. Copy Pilot.txt and Replay.txt to Assets/Drive as Pilot.cs and Replay.cs. Copy Measure.txt to Assets/Editor/Measure.cs. Run the Unity 6000.3.29f1 executable from the project root using the commands below. Give the QA bundle its own identifier so it cannot change the shipped game's scores.

```sh
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/measure.log"
app=Builds/FinalScene/Session.app
plutil -replace CFBundleIdentifier -string com.svitworks.sideways.scenecheck "$app/Contents/Info.plist"
codesign -f -s - "$app"
export SIDEWAYS_TEST="$(mktemp -d)"
"$app/Contents/MacOS/Sideways" -screen-fullscreen 0 -screen-width 1280 -screen-height 800 -logFile "$SIDEWAYS_TEST/player.log"
```

Use a new empty directory for each run. A file named film inside it enables recording every second frame. A file named shoulder instead starts a separate three-second contact test on the left shoulder at the timber landing. Leave both files absent to measure timing. For a build without the watershed meshes omit InspectTerrain() from TestStart. The original timing run did not have this optional terrain check or shoulder branch.

The pilot is the continuous river route with handbrake entries on the first ascent and descent. Inputs are supplied at 60 Hz. The player runs its regular 180 Hz physics, production HUD and camera. Simulation time per frame is fixed to 1/60 s for repeatable comparisons. Frame pacing uses an independent stopwatch. Run compare.py with the original and updated capture directories to check every state sample. The script omits startup and a short window around each synchronous screenshot for its frame-time percentiles. Do not mix video capture into the timing comparison.

For the movie, compile Mix/Mix.csproj after a regular Mac build. The audio pass uses the production Sound.cs generator. It replays the logged controls through Motor.cs, re-anchoring to the Unity velocity and yaw each frame. It only accepts a run with no impacts and no gravel at the vehicle centre. It produces mono 48 kHz float PCM matched to simulation time. This avoids stretching live audio when synchronous frame readback slows the player.

```sh
dotnet run --project Tools/Scene/Mix -- "$SIDEWAYS_TEST/route.csv" "$SIDEWAYS_TEST/mix.raw"
ffmpeg -framerate 30 -start_number 1 -i "$SIDEWAYS_TEST/v%04d.jpg" -f f32le -ar 48000 -ac 1 -i "$SIDEWAYS_TEST/mix.raw" -c:v libx264 -preset fast -b:v 6900k -pix_fmt yuv420p -c:a aac -b:a 160k -af 'afade=t=in:d=0.1,afade=t=out:st=89.7:d=0.3' -movflags +faststart Route.mp4
```

The test files live outside Assets in the release tree. Rebuild release packages from that clean tree.
