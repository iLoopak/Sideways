# Reproducing Depth & Motion

Use Unity 6000.3.29f1 on an Apple M2 Mac, .NET 8, Python 3 and ffmpeg. Keep disposable QA checkouts apart from production. Run each player alone. The tests use isolated bundle IDs and fresh fixture names. The visual comparisons and timing runs are separate. Do not copy QA sources into release builds.

## Build the comparison pair

Copy this folder into a Wave 19 checkout (`f9edc476`). Keep prior Finish fixtures and logs available under Builds/QA and Logs, including the original daylight and night-rain estate tapes and the surfNew probes. The [previous harness](../Finish/README.md) describes those references.

Run `python3 Tools/Depth/qa.py` once per disposable checkout. On the final checkout also run focus.py then tag.py in Tools/Depth. These select a rolling outer-wheel shoulder test and record actual rear-wheel pavement flags. Build using Unity with `-batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing`. Keep the old Builds/DepthQA as Builds/DepthBase alongside the final Builds/DepthQA. The scripts use the player executable with a window size of 1280 × 800. The normal scene and game menu start before the scripted player selects Continuous and equips Runa 16.

## Main tests

Run shell scripts below with bash in the project root, using the Tools/Depth prefix. Keep recording, encoding and builds away from measurements.

- Run final.sh, repeat.sh, banks.sh and menu.sh. The menu experiment uses the older long menu waits through the film flag while nocapture returns before every pixel readback. The sky is locked to dry. Compare the overlapping ticks because the long confirm hold adds seven drive samples before logging. Use `python3 -B Tools/Depth/measure.py final`, repeat and banks as separate invocations. Run dwell.py for the input delay. Statistics include the full interval between each pair of logged frames. Only the short repeat.sh cases disable v-sync and the frame cap.
- Run regress.sh then check.sh. The latter requires the Wave 19 finish event references. Use offline.sh from a clean checkout with a Mac build present. It compares handling and fleet reports byte for byte.
- Run capture.sh d19 and motion.sh d19 with the baseline in DepthQA, then capture.sh dRelease, motion.sh dRelease and film.sh with the final build in DepthQA and the baseline in DepthBase. Film names beginning with surface come from Wave 19. The matched older dust fixture needs focus.py applied to the pre-motion build. Count a dirt sample when a rear wheel leaves asphalt, independently of the centre of mass. For motion and shot review, run `python3 -B Tools/Depth/gallery.py air motion drives events`. The galleries reference intermediate art reviews which require the local stage captures. Each pair uses the same fixed input ticks. Film playback is one image per three render samples at 20 fps without audio.

## Development experiments

The report includes measurements, stills and traces from intermediate builds. These were local experiments. Only the accepted production code is in the game. The full stage art and binary builds are not required to reproduce final timing.

- probe.sh Hill surveycost blank noshadow novfx nohud offset and probe.sh Ridge surveycost blank record camera visibility and selective exclusions on Wave 19. hitch.py takes the resulting fixture names. The blanks intentionally disable all world draws late in the drive.
- delay.py applies to the Wave 19 Effects.cs and injected Replay.cs before replacing the old decal system. Use probe.sh Hill late and probe.sh Ridge late novfx. restore.py removes the delayed submission experiment. cold.py is a separate disposable test on the pooled player, before measuring cold and warm. It disables the first-frame draw only when the cold marker exists. Run cold.py restore before building the final test player.
- light.sh compared the lighting layer to DepthBase. split.sh used DepthLight and DepthWake to isolate the cost of the air and motion layers. scale.sh and quick.sh were the first partition trial. repeat.sh measures the accepted grouping. Historical comparisons in measure.py use those intermediate fixture names. Use `python3 -B` to avoid local bytecode caches.

For release run Ship.Windows on Win64 then Ship.Mac on OSXUniversal without injected QA. Verify both archives, check the managed assemblies, verify the local and extracted Mac bundle signatures and launch through Launch Services.
