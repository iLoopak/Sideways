# Two Banks verification

Use a disposable checkout of this revision on macOS, with .NET 8, Unity 6000.3.29f1, the Mac and Windows modules and ffmpeg. Keep ordinary preferences independent. All fixture names below become temporary bundle suffixes. Use a fresh Builds/QA output root when reproducing. A separate Wave 16 checkout provides the retained Builds/RidgeQA player, original reference CSVs and logs listed in verify.sh. The shipping builds do not have these fixtures.

1. From the project root build Ship.Mac as in the main README. Run `bash Tools/Banks/run.sh` for the six paths per vehicle. Negative 4 and 40 run the alternate direction, absolute 40 uses the outer lane. The bench extracts road contact without old hub objects. Native runs include the objects.
2. On the disposable QA copy only, run `python3 Tools/Banks/qa.py`. Use Unity batch mode with `-quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing`. This composes the prior disposable fixtures, substitutes the bench coach and adds frame, focus, collection and draw sampling. Never ship this copy. The player runs three 180 Hz steps per driving sample. Film captures each second render sample and encodes at 30 fps.
3. Run the following sequentially. The original film runs precede a final distant terrain fix beyond the bridge and behind the works. bankEarly, bankDraft and quayPlan in gallery.sh are retained pre-fix captures. Use quayAtlas for the final survey.

```bash
bash Tools/Banks/play.sh quayPlan Fleet survey
bash Tools/Banks/play.sh quayLocal Fleet "hill banks loop enter equipped"
bash Tools/Banks/play.sh quayArches Fleet "hill banks outer equipped film dnf"
bash Tools/Banks/play.sh quayReopen Fleet "hill banks outer resume" quayArches
bash Tools/Banks/play.sh quayLoop Fleet "hill banks equipped film"
bash Tools/Banks/play.sh quayBest Fleet "hill banks resume" quayLoop
bash Tools/Banks/play.sh quayNight Fleet "hill banks loop outer reverse equipped film" quayNight 1280 800 runa 5
bash Tools/Banks/play.sh quaySun Fleet "hill banks loop outer equipped" quaySun 1280 800 runa 2
bash Tools/Banks/play.sh quayCompact Fleet "hill banks loop reverse" quayCompact 1280 800 pico 6
bash Tools/Banks/play.sh quayLong Fleet "hill banks outer" quayLong 1280 800 regent
bash Tools/Banks/play.sh quayLegacy Legacy
bash Tools/Banks/play.sh quayStreet Street
bash Tools/Banks/play.sh quaySummit Race timed
bash Tools/Banks/play.sh quayProof Proof
bash Tools/Banks/play.sh quayStock Proof resume quayProof
bash Tools/Banks/play.sh quayWorkshop Fleet tour
bash Tools/Banks/play.sh quaySky Fleet climate
bash Tools/Banks/play.sh quayEstate Fleet "hill equipped"
bash Tools/Banks/play.sh quayKiln Fleet "hill ridge equipped"
bash Tools/Banks/play.sh quayRival Race "ridge timed"
bash Tools/Banks/play.sh quayFreight Fleet equipped
bash Tools/Banks/play.sh quayAtlas Fleet survey
bash Tools/Banks/play.sh quayRidgeProbe Fleet "hill ridge loop equipped timed" quayRidgeProbe 1280 800 runa 1
mkdir -p Evidence/Banks
bash Tools/Banks/bench.sh
python3 Tools/Banks/pacing.py > Evidence/Banks/Pacing.txt
python3 Tools/Banks/focus.py > Evidence/Banks/Focus.txt
python3 Tools/Banks/district.py > Evidence/Banks/District.txt
bash Tools/Banks/verify.sh
bash Tools/Banks/gallery.sh > Evidence/Banks/Films.txt
```

The timing tools use successive monotonic timestamps. The index for p95 and p99 is floor(N × percentile) on sorted intervals. The old course retains identical screenshot triggers in all three conditions. The river course uses timed mode with no in-drive screenshots. The separate ridge probe compares every non-clock state with highDayA. Draw counts come from a sampled Unity counter that can return zero. Allocated bytes are sampled every 120 frames.
