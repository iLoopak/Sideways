# Summit Duel checks

Run `bash Tools/Duel/run.sh` after building the macOS player. It compiles the shipping Motor, Vehicle and Duel against UnityEngine.CoreModule. The generated Road.cs uses the actual pass profile and boundary resolver. It omits civilians and the buildings down in the industrial yard. The benchmark uses three control policies across the five player cars and three difficulty settings. Each field sample counts two rival starts. The Strix lift test varies the lift point and pace. Its two-car penalty count includes the entire race, so a marked failure can also be a later incident.

For native QA use a disposable source checkout. Copy Replay.txt to Assets/Drive/Replay.cs and Measure.txt to Assets/Editor/Measure.cs. Run Unity with `-batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing`. Use a new isolated CFBundleIdentifier on Builds/Duel/Session.app, then ad-hoc sign the bundle. This is important because the harness seeds an old score. Set SIDEWAYS_TEST to an absolute, existing output directory and run the executable with `-screen-fullscreen 0 -screen-width 1280 -screen-height 800` and a dedicated -logFile. No tests run in the shipping app.

- An empty file named film in the output directory records every other rendered frame at 60 simulation frames/s. Run `bash Tools/Duel/encode.sh /path/to/frames` for the continuous 30 fps movie.
- A file named resume in a fresh directory, using the same bundle identifier as the completed race, checks persistence and abandonment.
- A file named timed with another clean bundle identifier disables mid-race stills. Use `python3 Tools/Duel/pacing.py /path/to/frames.csv`. The timer includes racing and the actual finish window. No menu, countdown or encoding intervals are included.

The native driver uses normal virtual keyboard, mouse and pad events for the menu. At green it submits steering, pedals and handbrake from Pilot at 60 Hz. The opponents evaluate controls at 180 Hz. All cars pass through the same 180 Hz motor and Judge. Remove both injected scripts and their generated metadata before installing the Scene or Traffic harnesses or building via Ship.
