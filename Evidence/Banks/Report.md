# Wave 17 · Two Banks

Baseline [3a70490](https://github.com/iLoopak/Sideways/commit/3a704908341ab2fd133d0c4a44b114475bc1d549). [Reproduction and fixtures](../../Tools/Banks/README.md).

## Drive east from the works

[Plan](Plan.jpg) · [First and revised native views](Review.jpg) · [Weather and crossing directions](Conditions.jpg) · [Fleet and local entry](Fleet.jpg)

The river continues 542 m beyond the original water mesh. The old east quay opens in free drive and the two new dry events. Teal Lock Bridge and the red East Arch connect the market bank to a fork between the river and warehouses. A freight viaduct crosses both banks and the narrow service passage. The original Riverside Rhythm keeps its closed boundary. No new rivals, traffic paths, synthetic guides or grip changes.

Quays.cs shares one set of stations between visible pavement, edge contact and tire tests. A 20 m market sweep feeds normal 12 m stretches. Lock Bridge narrows from 10 to 8.2 m and East Arch from 12 to 10.9 m. Both rise 0.38 m over a 21 m sinusoidal crown with level ends. The 3.895 m throat uses the largest disc half-width plus longitudinal reach projected at 12 degrees, with 0.66 m extra on each side. The parallel fork gives free drivers a wider option. The tight section is solo competition.

Waterfront.cs builds original meshes in the existing runtime batcher. The first drive exposed a sudden asphalt change and a hard lawn edge. The revision blends the old asphalt into the new aggregate and carries the old turf treatment into the planted river walk. Market stalls and more verge planting bring detail into the driving view. A final distant terrain adjustment after filming keeps the river open past East Arch and fills the ground behind the old bank. Plan, performance and regression runs use this final geometry. The overview uses an elevated QA camera. Driving stills use the gameplay camera.

## Native results

| Scripted run | Distance | Time | Style | Result |
|---|---:|---:|---:|---|
| [Two Banks](TwoBanks.jpg), fitted Runa | 838.570 m | 64.522 s | 3,168 | Gold |
| [Freight Arches](Arches.jpg), fitted Runa | 627.699 m | 51.683 s | 3,076 | Gold |
| Freight Arches, Regent | 628.509 m | 51.811 s | 2,178 | Silver |

[Uncut Two Banks](quayLoop.mp4) · [Uncut Freight Arches](quayArches.mp4) · [Night rain round trip](quayNight.mp4) · [Film checks](Films.txt)

[Run log](Runs.txt). Continuous practice from the loading bay through both crossings and back covered 1,328.233 m in amber light and 1,328.163 m in reverse order in night rain. Pico took the river fork in mist over 1,286.098 m. Zero impacts, gravel or resets. The timed Runa river fork covered 1,286.799 m. Distances are integrated travel including the approach. These are native scripted inputs, with video encoded from consecutive alternating render frames at simulation speed. No human driving evaluation or physical pad test.

Keyboard route navigation, mouse confirmation, garage selection and virtual pad retry passed. E opened the nearby Freight Arches board from free drive. Both Runa records restored five splits, the workshop build and visible ghost after relaunch. Freight Arches timed out on a stationary retry and preserved the best. IDs 17 and 18 use the existing svit.lines.v1 route/car keys. [Profile checks](Profiles.txt) cover 100 distinct Mastery keys, 20 stationary failures and 60 drives including both forks in both directions for every car. Smallest scripted clearance was 0.431 m in the Flint. This is measured path clearance, no guarantee at arbitrary slip angles.

## Frame pacing

Apple M2, Metal, 1280 × 800, fitted Runa. One player at a time. Values below are medians of three runs per condition except the last column, which shows the largest single interval across those runs. One three-condition control warmup was excluded. All times in milliseconds.

| Course | FPS | Mean | Median | p95 | p99 | Worst |
|---|---:|---:|---:|---:|---:|---:|
| Estate Wave 16 | 59.166 | 16.902 | 16.675 | 17.680 | 18.415 | 116.03 |
| Estate Wave 17 | 59.160 | 16.903 | 16.675 | 17.839 | 18.629 | 116.09 |
| Estate night rain | 59.155 | 16.905 | 16.692 | 18.133 | 20.293 | 1,000.07 |
| River round trip dry | 59.991 | 16.669 | 16.672 | 17.584 | 18.032 | 37.92 |
| River round trip night rain | 59.974 | 16.674 | 16.665 | 17.732 | 18.295 | 47.53 |

[Matched controls](Pacing.txt) kept the same still triggers, including their costs. All 4,907 samples agreed per run except time. Median dry p95 increased 0.158 ms. Mean draws held near 125.3. Sampled Unity allocation rose from about 199.4 to 217.5 MB. This is total sampled allocation, not allocation per frame.

[River traces](District.txt) include 6,988 identical states per run without in-drive screenshots. Mean draws were 126.7 dry and 140.6 in rain. No sampled focus loss. The longest interval inside the district was 23.031 ms. The full runs peaked on the original hub approach. No locked frame rate claim.

**Two open performance issues**

* [Focus traces](Focus.txt) show a 1,000.076 ms gap in estate Rain A at frame 2,572, x 17.157, z 293.091, 83 frames before the nearest capture. Focus was true on both sides, the collection count held at 153 and draws read 135. The following 2,335 intervals averaged 58.82 FPS. Wave 16's sustained 31.31 FPS collapse did not recur. Sampling cannot exclude an OS pause or identify a GPU cause.
* [Separate highland probe](Probe.txt) matched 12,722 prior states on the 2.31 km circuit. The shorter repeatable hitch persisted at x 71.027, z 703.816, reaching 54.73 ms with focus and no collection. The draw counter read zero there and cannot establish actual GPU load.

## Compatibility

[5,401 gameplay and camera samples](Matched.txt) and [3,093 traffic states](Traffic.txt) matched the prior player. [Legacy checks](Legacy.txt) include 80 traffic checks, both Duel results, workshop, garage, climate, Freight and estate. The unfilmed Kiln and Ridge Duel traces started 7 and 47 samples earlier than the reference films. All reference ticks through finish matched after aligning starts. [Handling](Handling.txt) and [fleet](Fleet.txt) outputs matched Wave 16 byte for byte. [Summit](Summit.txt) · [Ridge](Ridge.txt) · [Estate](Estate.txt) · [Freight](Freight.txt).

[Production checks and SHA-256](Release.txt). The Universal macOS player launched via Launch Services on Apple M2. Its ad hoc signature passed deep strict verification before and after archive extraction. No Developer ID or notarization. Windows x64 was cross-built only. Both ZIPs passed integrity and managed assembly checks for route names and absence of private fixtures. Archives stay in the local Builds folder.
