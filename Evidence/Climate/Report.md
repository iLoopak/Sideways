# Living Valley · Wave 15

Baseline [ea94008](https://github.com/iLoopak/Sideways/commit/ea94008298ca9f60acbe21bd0b201c3724b286df). The commit containing this report carries the tested shipping changes. [Native drive](Living.mp4) · [reproduction](../../Tools/Climate/README.md) · [release verification and SHA-256](Release.txt).

## Playing

Play → Free Drive starts the 24-minute cycle at 16:00. Change conditions on the grid, under Settings or with C / D-pad right in free drive. Fixed skies, Continuous and traffic practice are unranked. Real event triggers remain active in Free Drive. G / LB suspends them. Use F / B to come back from an event. The sky selection and opt-in practice coach persist. The clock stays in memory for the session.

Version 1 uses seed 41, elapsed free driving ticks and a repeating weather envelope. It reads the 180 Hz timeline. No Motor or tire changes. The shaders use a moving sun, warm windows, cool river tint, a bounded wet highlight, lamp pools and car-relative headlight and brake cues. Rain uses a single prebuilt 1,800-streak field, existing particles for wheel spray and filtered noise in the existing sound mix. These are stylized lighting cues without beam occlusion or simulated puddle depth. Legacy day restores the original sun, background and shader path.

## What the camera shows

- [Projected guides before and after](Guidance.jpg). Wave 14 on the left, Wave 15 on the right. Garden Bend shows RIGHT CLIP at 3 m. At Assembly Hall the next cue changes to EXIT at 18 m. The amber map target moves with the objective. Curbs, lane paint and the physical junction sign stay in place. [Grid, finish, results and ghost](Finish.jpg).
- [Both approaches to Garden Bend](Bend.jpg). Columns show dry day and night rain. The fitted Runa comes uphill at 43 km/h and returns from the other side at 48 km/h. The light cone shows the next bend and dashed paint. Peripheral trees and the unlit shoulder lose contrast in rain. [Wider route sample](Roads.jpg).
- [Vela presets](Skies.jpg) in selector order, [two-hour clock samples](Clock.jpg), [settings, optional coaching and event handoff](Assist.jpg). [Factory and river](Mill.jpg) use inspection cameras to show the horizon and windows. [Brake comparison](Brake.jpg) isolates off/on shader input on a stationary car in a closer rear view.
- The 87.67 s film is a separate uninterrupted native QA capture through the garage and an 826.979 m round trip with no impacts, gravel or resets. The clock runs at 17× during the drive. The scripted input runs at normal simulation speed. Every second frame was encoded at 30 fps, 960 × 600, without sound. This is simulation playback, separate from the wall-clock benchmark.

## Matched M2 pacing

Apple M2, Metal, 1280 × 800 windowed, high quality, same Runa 16 with all six slots fitted, Continuous, forest road through the estate and back. One warmup per condition, then three rounds of Wave 14 → Wave 15 fixed dry → Wave 15 night rain. Separate application launches, no concurrent players. Each run logged 4,907 identical non-time samples and 4,906 end-of-frame wall intervals. Medians of the three run statistics below, except worst and peak which are maxima across all three. Times in ms.

| Player | FPS | Mean | Median | p95 | p99 | Worst | Mean draws | Peak draws | Peak allocated bytes |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Wave 14 | 59.191 | 16.894 | 16.702 | 18.373 | 19.189 | 146.238 | 119.8 | 322 | 187155143 |
| Dry | 59.162 | 16.903 | 16.685 | 18.123 | 18.965 | 115.071 | 125.6 | 330 | 187146655 |
| Night rain | 59.226 | 16.885 | 16.706 | 18.364 | 19.519 | 108.455 | 126.8 | 317 | 187164735 |

Dry changed median by −0.017 ms and p95 by −0.251 ms against limits +1 and +2. Rain added 0.241 ms p95 against +3. [All runs](Pacing.txt) include the retained driver's synchronous stills. Every measured worst interval landed at a capture or one frame later. Excluding identical windows around those positions gives median FPS 59.91 / 59.90 / 59.92, with remaining worst frames 53.10 / 96.59 / 50.39 ms. The dry outlier remains unexplained. No locked 60 claim. The allocation metric samples Unity total allocated memory every 120 frames. It cannot resolve individual GC allocations or VRAM. Compressed frame CSVs alongside this report include warmups.

## Functional checks

- [Lifecycle](Loop.txt). Twenty switches, pause, two accelerated 240-sample days covering rain, drying, mist, gold, night and daylight. A Vela drove into Clipping Point during full rain at live tick 54,961. The event timer expired on dry day. The tick held through results and retry. Confirming exit restored rain within the first 45 live ticks. Night rain and coach survived relaunch. Mouse, keyboard and virtual pad exercised. The fixed Runa practice runs accumulated style without writing a free-drive best.
- [Route checks](Checks.txt). All 1,896 Brick Terrace telemetry rows matched Wave 14 except wall time. Five clean sectors, gold at 2,933 in 31.628 s. Record, splits, visible ghost, selected kit and old score survived relaunch. After a 12-frame QA settling interval the virtual Y edge registered at frame 2,092 and Drive was active at 2,094. Keyboard retry also passed. The earlier intermittent scripted miss did not recur here. Its root cause remains unproven. No shipping input delay added.
- [Legacy](Matched.txt) matched 5,401 gameplay and camera samples. [Traffic](Traffic.txt) matched 3,093 states with 80 checks passed. [Summit Duel](Duel.txt) reproduced all three racers' results. [Workshop](Workshop.txt) covered Freight medal, timeout, fitting, damage, repair, relaunch, fallback and stock. [Handling](Handling.txt) and [fleet](Fleet.txt) byte-matched Wave 14. [Freight](Freight.txt) seam checks and [ten-car estate tests](Profiles.txt) passed.
- Native runs used scripted controls. No physical gamepad, human driving assessment, independent audio listening test or Windows runtime test. The Mac release uses local ad-hoc signing. No paid assets or services. Future districts and campaign remain queued.
