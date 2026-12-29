# Depth & Motion · Wave 20

The reference is [Wave 19](../Finish/Report.md) at `f9edc476`. Comparisons show the previous player on the left and the accepted pass on the right, except where a development stage is labelled. No new map, car, economy, story or moving railway and boat systems were added. The train and vessels are recorded for a separate wave after First Shift.

## Native viewing guide

| Conditions | Uncut factory to terrace drive | Driving camera | Low inspection camera |
| --- | --- | --- | --- |
| Dry daylight | [81.8 s](Run1.mp4) · [frames](Run1.jpg) | [Day](Drive1.jpg) | [Day](View1.jpg) |
| Amber river | [81.8 s](Run2.mp4) · [frames](Run2.jpg) | [Low sun](Drive2.jpg) | [Low sun](View2.jpg) |
| Night rain | [81.8 s](Run5.mp4) · [frames](Run5.jpg) | [Rain](Drive5.jpg) | [Rain](View5.jpg) |

[Additional north bank and freight views](FreightQuay.jpg) show the final day, amber and rain presets. [Mastery cues and surface detail](Mastery.jpg) use scored drive frames. All films use a native 1280 × 800 source, sampled every third render frame and paired at 20 fps at simulation speed without sound. [Film checks](Films.txt) include telemetry and decoded frame counts. Each continuous run begins after menu selection, uses a fitted Runa and returns without contact or restart. The independent location survey uses fixed poses and an inspection camera. Three initial survey placements landed off the road. They were repositioned for the single-build sheet and excluded from matched pairs.

### 1 · Distance and light

[Air.hlsl](../../Assets/Surface/Air.hlsl) measures distance beyond the subject, accounting for the existing crane pullback. Short wavelengths scatter more strongly. The near field keeps the car, road and clipping cues clear. Rays through trees and buildings use six samples from the actual directional shadow atlas at low sun. The first amber pass lifted too much pavement. The revision confines the effect to partially blocked light and reduces the distance tint close to the car. [First pass between original and final](LightStudy.jpg). Recessed windows now use the orientation of the facade, warm room lights and a second plane for shutters or workshop framing. The existing residential mesh glass swatch selects the domestic treatment. Roads, verge fields, material masks, weather clocks and camera transforms remain intact.

The fixed camera uses a constant rotation, with look-ahead and pullback already smoothed independently. Matched frames showed no orientation jump that justified changing interpolation. The game camera looks down at 53 degrees, so the skyline is most apparent in the lower inspection frames.

[Amber comparison](Air.txt) uses 4,907 matching driving samples per player. Baseline, revised lighting alone and final averaged 59.89, 59.93 and 59.98 FPS. Their p95s were 18.013, 18.577 and 17.943 ms. The same 138.9 mean draws were recorded before and immediately after lighting. Final grouping increased this to 141.3.

### 2 · Contact and motion

[Dry slide](smoke.mp4) · [Smoke sheet](smoke.jpg) · [Night rain](rain.mp4) · [Spray sheet](rain.jpg) · [Shoulder contact](dust.mp4) · [Dust sheet](dust.jpg)

The dry plume follows rear slip, load, speed and tire heat. Opposing curls follow the original heading of each puff, so the wake lifts away as the car changes direction. Water fans outward from each tire and reduces rubber smoke. The [first rain pass](SprayStudy.jpg) in the centre column was hard to see, so the final droplets catch more light. Dry grit is warmer and lower. Small hot exhaust wisps use sustained throttle, rpm and authored outlet positions. They share the bounded 448-particle emitter. Wind acts on the tagged player wake only, leaving contact bursts and rivals on their original trajectories.

These short test fixtures deliberately run through contact. The controlled yard slide reaches a barrier near the end. The dust fixture starts rolling on the forest margin and has 46 frames with a rear wheel outside pavement even though the centre remains paved. Its reference uses the approved lighting stage with the original tire implementation, as the first stationary shoulder fixture had too little exposure to dirt. All 330 driving samples match for each pair. The [separate unfilmed runs](Motion.txt) peaked at 85, 83 and 162 active particles in dry, rain and shoulder tests. Their final p95s were 18.237, 18.017 and 17.771 ms. The short sequences measure these manoeuvres only.

### 3 · Rendering cost and the two hitch sites

The forest and ridge both stalled at the first submission of skid geometry. The [visibility probes](Isolation.txt) show no coincident static mesh transition. Removing world draws stopped the hitch, but disabling shadows, particles or the HUD separately left the forest spike. [Delaying only the skid draw by twelve frames](Delay.txt) moved the forest peak from frame 384 to 396 and the ridge peak from 7,740 to 7,752. The new peaks measured 51.219 and 53.226 ms. At frame 7,740 the delayed case took 16.353 ms. Disabling the particle renderer also removed the earlier spike around frame 7,735 while leaving the first skid draw at 56.176 ms.

[TyreMarks.cs](../../Assets/Drive/TyreMarks.cs) prepares the two transparent paths during the opening view with a zero-opacity particle and strip, then clears them on the first frame end. This moves first-use work into startup. It does not demonstrate which driver or engine operation blocked the render callback. The tire system keeps the 160 historical flushes and replaces one slot at a time in up to 20 reusable meshes. The [cold versus prepared player test](Prime.txt) changed frame 384 from 40.416 to 15.630 ms. Subsequent full drives confirm the effect.

| Full dry run | Forest frame 384 | Ridge frame 7,740 | Ridge local p99 | Ridge local max |
| --- | --- | --- | --- | --- |
| A | 51.279 → 16.439 | 55.427 → 16.818 | 18.718 → 18.042 | 55.427 → 33.356 |
| B | 45.726 → 17.675 | 53.951 → 17.690 | 21.295 → 18.951 | 53.951 → 23.921 |
| C | 50.100 → 16.119 | 55.410 → 15.788 | 18.254 → 20.805 | 55.410 → 25.659 |

Intervals are wall milliseconds, with 120 samples either side for each local window. The rainy ridge frame changed from 62.420 to 16.842 ms. The three dry intervals at frame 7,735 were 16.907, 16.918 and 17.246 ms after the pass. There were no focus losses. Previously recorded reference data comes from [Wave 19](../Finish/AfterProbe.txt).

A **separate pre-input pause** remains. [Longer menu tests](Dwell.txt) move the delay from x 13–14, z 42–43 to x −2.4, z 16, still around 12.2 s from the start of the instrumented session. It also occurred with the world hidden and without any capture or collection. This supports a time-dependent cause in the test environment. We have no evidence identifying the underlying subsystem or establishing the frequency in ordinary play. The isolated 95.886 ms return delay and earlier one-second estate pause did not recur. The estate window reached 20.221 ms across the six new runs.

#### Scale decision

The original 390,148-vertex works batch included the railway, workshops, terrain and props. The [first split](Scale.txt) lowered submitted triangles but increased mean draws to 120.8 from 101.6. Median uncapped run rate fell to 190.3 from 209.9 FPS. [Lighting and motion builds before partitioning](Intermediate.txt) also ran slower, so the extra draws alone could not explain the change. The final shader skips low-sun work outside amber light and uses a loop for the shadow samples. The accepted layout groups the yard equipment and pipes, keeps the railway and two sides of the factory independently culled, and lets the flat yard receive shadows without casting them. [Matched views](Scale.jpg) check coverage. No distance-switched terrain, tree or facade LOD was introduced. No visible pop justified replacing the existing fixed terrain chunks. No new texture maps were required.

[Three alternating uncapped repeat pairs](Repeat.txt) cover 640 matching samples from the yard to the forest. The median run rates were 215.48 → 214.66 FPS, median frame 4.075 → 4.307 ms, p95 8.156 → 8.290 ms, p99 9.527 → 9.366 ms, worst 32.139 → 11.922 ms. Mean reported triangles fell from 1.471 M to 1.320 M. Mean draws rose from 101.6 to 114.1. The accepted tradeoff is less submitted geometry and a much smaller first-use spike for a small increase in median time. These changes were measured together. This experiment cannot quantify the independent effect of each shader and mesh change.

## Full drive measurements

Apple M2, Metal, Unity 6000.3.29f1, 1280 × 800 window, full resolution, 2× MSAA. The default frame cap is active. Each player reached the grid through the menu, one launch at a time. Recording and timing were separate. These are elapsed intervals between complete successive driving samples, including stalls. The dry and rainy estate and dry ridge rows compare three passes per build to the existing Wave 19 references. Rainy banks includes the original pair and two additional pairs in opposite order. Other rows have one pair. Repeated entries use medians of run statistics and the single largest interval per build. Draw counts are averages. MB is sampled peak total Unity allocation every 120 frames in decimal MB. These samples do not measure startup allocations, per-frame allocations or GPU residency.

| Drive | FPS | Median ms | p95 ms | p99 ms | Worst ms | Draws | MB |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Estate day | 59.944 → 59.938 | 16.672 → 16.673 | 17.982 → 17.754 | 19.137 → 18.749 | 51.279 → 43.764 | 126.7 → 128.3 | 222.01 → 221.94 |
| Estate rain | 59.927 → 59.986 | 16.678 → 16.674 | 18.314 → 17.812 | 19.854 → 18.663 | 53.003 → 45.851 | 128.1 → 129.3 | 222.02 → 221.95 |
| Ridge day | 59.960 → 59.947 | 16.659 → 16.672 | 18.151 → 17.820 | 19.026 → 18.649 | 95.886 → 42.125 | 116.2 → 117.5 | 221.74 → 221.94 |
| Ridge rain | 59.929 → 59.686 | 16.683 → 16.675 | 17.945 → 17.801 | 18.855 → 19.206 | 62.420 → 41.249 | 118.0 → 119.0 | 221.74 → 221.92 |
| Banks day | 59.983 → 59.939 | 16.692 → 16.695 | 18.242 → 18.639 | 19.164 → 20.006 | 31.291 → 32.812 | 126.3 → 129.8 | 221.82 → 222.01 |
| Banks rain | 59.962 → 59.979 | 16.673 → 16.692 | 18.223 → 18.661 | 19.494 → 20.166 | 48.332 → 40.506 | 139.6 → 143.7 | 221.82 → 222.00 |

[All runs](Pacing.txt) · [Rainy river repeats](BanksTiming.txt) · [Method](../../Tools/Depth/README.md). Banks rain p95 rose by 1.049 ms on the first pair, rose by 0.438 ms on the second and fell by 0.537 ms on the third. The table retains all three. New river p95 and p99 remain higher overall. No claim of locked 60 FPS. Draw and triangle recorders occasionally aggregate submissions across samples. Compressed traces are included alongside the summaries.

## Compatibility and delivery

The [5,401 legacy gameplay and camera samples](Matched.txt) and [3,093 traffic states](Traffic.txt) matched. The comparison excludes visual particle counts and wall-clock timing. [Native checks](Legacy.txt) include 80 traffic checks, both Duel results, fitted-car workshop, dent and repair, record and ghost relaunch, weather pause and two cycles, retry, keyboard, mouse and virtual gamepad. All six event traces matched the prior non-clock driving samples. The measurements use the existing 180 Hz Motor. Handling, weather timing, scores, records and ghost formats are unchanged.

[Vela handling](Handling.txt) and [ten-car profiles](Fleet.txt) matched Wave 19 byte for byte. Offline checks also covered [Duel](Duel.txt), [Brick Terrace](Estate.txt), [Freight](Freight.txt), [highland](Ridge.txt) and [both banks](Banks.txt).

[Release checks and archive hashes](Release.txt) cover `Builds/Sideways-macOS.zip` and `Builds/Sideways-Windows-x64.zip`. Both archives passed CRC and managed assembly checks for the expected game content and absence of known QA hooks. The Universal app at `Builds/Mac/Sideways.app` launched via Launch Services on Apple M2 and initialized Metal. Its ad hoc signature passed strict verification locally and again after extraction. The app is not notarized. The driving and input checks were scripted, with virtual gamepad input. No human driving evaluation, physical pad, Intel Mac or Windows runtime was tested. Windows x64 was cross-built.

Unity emitted a possible uninitialized return warning for `ValleyAir` on Metal and D3D11. The early return uses the color initialized on the preceding line and the low-sun branch returns the same variable after lighting. I retained the measured shader. The native Metal review showed no corresponding visual artifact. D3D11 rendering remains unverified.
