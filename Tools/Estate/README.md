# Brick Terrace validation

Run from the root of a clean disposable checkout on macOS with Unity 6000.3.29f1 and an existing Mac player for the managed Unity reference. The three Blender 4.5 sources and exports can be regenerated with Blender in background mode using `-P Tools/Estate/models.py`. No external model downloads are involved.

1. Run `bash Tools/Estate/run.sh` for the ten-profile harness. It extracts the production road solver without traffic or factory obstacles. The driving input is in Coach.txt. The solver and scoring run at 180 Hz.
2. Run `python3 Tools/Estate/qa.py` once. It extends the disposable Workshop harness with a district driver, optional orthographic survey and construction timer. Compile with the Unity editor in batch mode, OSXUniversal and executeMethod Measure.Pacing. Never ship this checkout.
3. Launch each fixture individually. Use a fresh output name and bundle ID for new trials. The runner signs only Builds/EstateQA/Session.app. The fourth argument selects a previous preference domain for relaunch. The last three arguments default to 1280 800 runa.

```sh
bash Tools/Estate/play.sh brickRuna Fleet "hill equipped"
bash Tools/Estate/play.sh brickResume Fleet "hill resume" brickRuna
bash Tools/Estate/play.sh brickPico Fleet hill brickPico 1280 800 pico
bash Tools/Estate/play.sh brickRegent Fleet hill brickRegent 1280 800 regent
bash Tools/Estate/play.sh brickPlan Fleet survey
bash Tools/Estate/play.sh estateBefore Fleet "survey before"
bash Tools/Estate/play.sh brickBack Fleet "hill loop reverse"
bash Tools/Estate/play.sh brickOut Fleet "hill loop film"
bash Tools/Estate/play.sh brickFilm Fleet "hill equipped film"
bash Tools/Estate/play.sh brickBaseA Fleet timed
bash Tools/Estate/play.sh brickHillA Fleet "hill timed"
bash Tools/Estate/play.sh brickTraffic Street
bash Tools/Estate/play.sh brickLegacy Legacy
bash Tools/Estate/play.sh brickDuel Race timed
bash Tools/Estate/play.sh brickProof Proof
bash Tools/Estate/play.sh brickStock Proof resume brickProof
bash Tools/Estate/play.sh brickTour Fleet tour
```

The before survey skips terrace construction. The gallery script also uses the retained estateDraft player captures from the first art review. Film fixtures capture every other rendered frame at 60 simulated frames/s. The free drive starts in the yard, takes the pass, circles the estate and ends back on the established forest road. Use Tools/Imports/results.py for timed runs without capture. Compare legacy and traffic CSV files with Tools/Scene/compare.py and Tools/Traffic/check.py. Use a clean production tree for Ship.Windows and Ship.Mac.
