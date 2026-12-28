# Beyond the Valley validation

Use the project root on macOS and Unity 6000.3.29f1. Keep one native job active at a time. Use disposable test checkouts and fresh QA preference domains. The production tree has no Pilot, Replay, RoadChecks or Measure files.

1. With the Mac player installed under Builds, run `bash Tools/Ridge/run.sh` to compile the real Motor, three-disc solver, route, mastery and duel logic against Unity assemblies. Like Estate, this extraction excludes civilian traffic and hub building contacts. The native player tests include the real scene.
2. Keep the Wave 15 ClimateQA binary and prior route data for the comparison. In a separate clean checkout run `python3 Tools/Ridge/qa.py` exactly once. Build OSXUniversal with `-batchmode -quit -executeMethod Measure.Pacing`. This extends the disposable [Climate harness](../Climate/README.md). Never ship this checkout.
3. Launch sequentially with the following fixtures. Reuse a fourth argument only when checking relaunch. The seventh argument chooses a vehicle ID, eighth fixes a sky. The gallery also uses ridgeLine from the first art review and kilnRun from the intermediate silo revision. Keep these originals for before/after comparisons.

```sh
bash Tools/Ridge/play.sh kilnRun Fleet "hill ridge equipped film"
bash Tools/Ridge/play.sh kilnGhost Fleet "hill ridge resume" kilnRun
bash Tools/Ridge/play.sh pineRace Race "ridge film"
bash Tools/Ridge/play.sh pineResume Race "ridge resume" pineRace
bash Tools/Ridge/play.sh pineRun Fleet "hill ridge pass" pineRun 1280 800 regent
bash Tools/Ridge/play.sh pineGhost Fleet "hill ridge pass resume" pineRun 1280 800 regent
bash Tools/Ridge/play.sh kilnLocal Fleet "hill ridge loop enter" kilnLocal 1280 800 pico
bash Tools/Ridge/play.sh ridgeAtlas Fleet survey
bash Tools/Ridge/play.sh quarryFinal Fleet "hill ridge equipped film"
bash Tools/Ridge/play.sh divideFinal Race "ridge film"
bash Tools/Ridge/play.sh ridgeCircuit Fleet "hill ridge equipped loop film" ridgeCircuit 1280 800 runa 1
bash Tools/Ridge/play.sh ridgeNight Fleet "hill ridge equipped loop reverse" ridgeNight 1280 800 runa 5
bash Tools/Ridge/play.sh ridgeStorm Fleet "hill ridge equipped loop" ridgeStorm 1280 800 runa 5
bash Tools/Ridge/bench.sh
python3 Tools/Ridge/pacing.py
python3 Tools/Ridge/district.py
bash Tools/Ridge/play.sh ridgeLegacy Legacy
bash Tools/Ridge/play.sh ridgeStreet Street
bash Tools/Ridge/play.sh ridgeSummit Race timed
bash Tools/Ridge/play.sh ridgeProof Proof
bash Tools/Ridge/play.sh ridgeStock Proof resume ridgeProof
bash Tools/Ridge/play.sh ridgeWorkshop Fleet tour
bash Tools/Ridge/play.sh ridgeSky Fleet climate
bash Tools/Ridge/play.sh ridgeEstate Fleet "hill equipped"
python3 Tools/Scene/compare.py Builds/QA/{skyLegacy,ridgeLegacy}
python3 Tools/Traffic/check.py Builds/QA/{skyStreet,ridgeStreet}
bash Tools/Ridge/gallery.sh
```

The two route pilots provide test inputs to the unchanged 180 Hz Motor. The scripted race player uses the production Pro pilot against Sport opponents. The uncut films encode alternate rendered frames at 30 fps. Full-length timing fixtures use a stopwatch without film or in-drive stills. The retained Estate comparison has fixed still captures in both players. Build production separately with Ship.Windows and Ship.Mac from a clean source checkout.

For the optional diagnostic pass apply `python3 Tools/Ridge/trace.py` once after QA injection and rebuild Measure.Pacing. The quiet runs defer CSV writing to the end of the session.

```sh
bash Tools/Ridge/play.sh highTrace Fleet "hill ridge loop equipped timed" highTrace 1280 800 runa 1
bash Tools/Ridge/play.sh highQuiet Fleet "hill ridge loop equipped timed quiet" highQuiet 1280 800 runa 1
bash Tools/Ridge/play.sh highReverse Fleet "hill ridge loop reverse equipped timed quiet" highReverse 1280 800 runa 1
python3 Tools/Ridge/trace_report.py
```
