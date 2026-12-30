# Open Roads QA

Use a test checkout and isolated, unused bundle suffixes. The tests add Unity Input System devices in the macOS player. They never need the shipping app's preferences. Only run one Unity editor or player at a time. Logs and raw frames stay under Logs and Builds/QA.

1. Keep the Wave 22 QA player at Builds/PassageQA/Session.app. Capture the initial control from the Wave 22 tree with `bash Tools/Passage/play.sh atlasPre Fleet "hill banks loop timed nocapture equipped" atlasPre 1280 800 runa 5`. The legacy comparators also use the existing finishLegacy, finishStreet and s22Verify fixtures.
2. Run `mkdir -p Builds/QA Evidence/OpenRoads Logs`, then `python3 Tools/OpenRoads/qa.py`. Use Unity 6000.3.29f1 with `-batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing -logFile "$PWD/openScale.log"`. Leave the native player windowed. Batch mode is only for the editor.
3. Run `bash Tools/OpenRoads/views.sh` and `bash Tools/OpenRoads/play.sh openFilm Fleet "atlas film"`. The first flow uses a real approach to Clipping point. The separate survey after the flow places a car on each start and sets the registry selection explicitly. This checks pinpoint alignment, entry, locks and return without purporting to drive the entire valley eighteen times. The film excludes these fixtures.
4. Run `python3 Tools/OpenRoads/gallery.py`, `python3 Tools/OpenRoads/contrast.py` and `bash Tools/OpenRoads/film.sh`. The gallery uses two older native stills from s22VerifySummit. The movie is every second rendered frame at 60 simulation frames per second, encoded at 30 fps. There are no omitted frames within that sequence. Keep capture and encoding separate from timing.
5. Run `bash Tools/OpenRoads/regress.sh` and `bash Tools/OpenRoads/check.sh`. Run `bash Tools/OpenRoads/chapter.sh s22bStory` then `python3 Tools/OpenRoads/chapter.py`. For the ten offline profiles and extracted edge checks use `bash Tools/OpenRoads/offline.sh`.
6. Use `bash Tools/OpenRoads/drive.sh` for a new Wave 22 control and two candidate drives, followed by stationary overlay measurements. Leave OPEN_PLAYER_FLAGS unset for standard threaded rendering. The first 600 moving samples and 150 frames per stationary panel are warmup. The raw traces retain all moving samples and the full measured intervals.
7. Run `python3 Tools/OpenRoads/qa.py clean` before using Ship.Windows and Ship.Mac. Never include the four temporary injection files or their metadata in a release. Use the root README build commands with openWin.log and openMac.log. Run `bash Tools/OpenRoads/release.sh` from the project root for signature, archive, assembly and checksum checks. Launch the shipping app separately.

With existing test data, preserve it and use new bundle suffixes instead of resetting any user preferences. The two relaunch paths and multi-session chapter must reuse their own test suffix within a test group.

### Focused map timing probe

The initial overlay runs (atlasMeter and atlasCheck) used map then overview. The extra probe atlasSwitch used the reverse order. To reproduce the earlier behavior on a test checkout, use Wave 22's Assets/Drive/MacActivity.cs for those three tests. Restore the current version and rebuild the QA player for the two final probes. The timing test now logs the Unity GC allocation recorder where available and Mono live heap usage as well as collections. Some Unity Mono builds leave the thread counter at zero and the frame recorder invalid. Live heap change cannot substitute for allocation volume.

```sh
bash Tools/OpenRoads/play.sh atlasActive Fleet 'atlas timings nocapture'
bash Tools/OpenRoads/play.sh atlasActiveReverse Fleet 'atlas timings nocapture reverse'
python3 Tools/OpenRoads/time.py > Evidence/OpenRoads/Pacing.txt
bash Tools/OpenRoads/play.sh atlasReview Fleet 'atlas'
```

The timing script also reads existing control and moving traces. The report lists each configuration. Use the same command with the earlier names for historical probes. Preserve any previous captures before using a test name again.
