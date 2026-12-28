# Living Valley validation

Use a disposable clean checkout for each QA build. Retain the Wave 14 EstateQA player from ea94008 and its brickRuna, brickStreet and brickLegacy outputs. See [Estate](../Estate/README.md). With Unity 6000.3.29f1 run `python3 Tools/Climate/qa.py` once from this revision's root. This layers the climate fixtures on the Estate driver and adds temporary result input tracing. Build OSXUniversal with `-batchmode -quit -executeMethod Measure.Pacing`. Never ship the instrumented checkout.

Each runner re-signs only its local Session.app with the requested test domain. Use fresh output names on a clean test account, reusing the fourth argument only when testing persistence. Run serially. The old player must be in Builds/EstateQA, the new one in Builds/ClimateQA. The performance script expects the original test names.

```sh
bash Tools/Climate/play.sh skyView Fleet views
bash Tools/Climate/play.sh skyLife Fleet climate
bash Tools/Climate/play.sh skySave Fleet "climate again" skyLife
bash Tools/Climate/bench.sh
mkdir -p Evidence/Climate
python3 Tools/Climate/pacing.py
bash Tools/Climate/play.sh skyFilm Fleet "hill loop equipped film"
bash Tools/Climate/play.sh skyRoute Fleet "hill equipped"
bash Tools/Climate/play.sh skyGhost Fleet "hill resume" skyRoute
bash Tools/Climate/play.sh skyStreet Street
bash Tools/Climate/play.sh skyLegacy Legacy
bash Tools/Climate/play.sh skyDuel Race timed
bash Tools/Climate/play.sh skyProof Proof
bash Tools/Climate/play.sh skyStock Proof resume skyProof
bash Tools/Climate/play.sh skyTour Fleet tour
bash Tools/Climate/play.sh skyBackDay Fleet "hill loop reverse equipped" skyBackDay 1280 800 runa 1
bash Tools/Climate/play.sh skyBackRain Fleet "hill loop reverse equipped" skyBackRain 1280 800 runa 5
python3 Tools/Scene/compare.py Builds/QA/{brickLegacy,skyLegacy}
python3 Tools/Traffic/check.py Builds/QA/{brickStreet,skyStreet}
bash Tools/Climate/gallery.sh
```

The optional eighth argument selects the sky by index. The film fixture adds 48 atmosphere ticks to each three-tick gameplay frame. No such override exists in production. For the offline checks run Tools/Estate/run.sh and Tools/Imports/benchmark.sh in the clean production checkout with output redirected to a separate evidence folder. Build releases with Ship.Windows and Ship.Mac from that clean checkout only.
