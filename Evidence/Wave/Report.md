# SIDEWAYS · The art of the perfect line

[Compare nine gameplay views](Compare.html) · [Watch Riverside Rhythm](Rhythm.mp4) · [Ghost](Ghost.jpg) · [Personal best comparison](Delta.jpg) · [Controls and route guide](../../README.md)

## Mill yard and waterfront

The steam main crosses the zebra markings between the two workshops. Raised roof lights, stencilled loading positions, clearance hatching and steel plates around the posts make the yard easier to read from above. Down on the quay, three intake pipes, a grated weir walk, moving white water and clusters of reeds identify the corners. The equipment stays beyond the guardrail. The road surface, collisions, motor and gameplay camera are unchanged.

The slider pairs the original scene run from 0c7f31d with a repeat of the same drive. Original frames 278, 1330 and 1530 come from the corresponding 30 fps movie source JPEGs. Other pairs use stills converted from PNG. Both cameras used the normal framing. The route graphics are off in these practice runs.

[Environment comparison](Environment.txt) · [Handling results](Handling.txt)

On Apple M2, Metal, High, 1280 × 800, the 90-second repeat matched all 5,401 recorded states through 16,200 steps, including position, speed, slip, score and camera coordinates. Wall time and smoke counts vary. Both runs averaged 59.9 fps. The 95th percentile frame time moved from 17.49 to 17.91 ms, and the worst measured frame from 38.52 to 41.12 ms. The scene comparator excludes warm-up and still capture windows. Terrain checks found no seam across 1,611 shared vertices. The minimum clearance across 2,285 road samples was 0.33 m. The .NET handling suite output matched the earlier scene report byte for byte.

## Riverside replay

The [63.77-second film](Rhythm.mp4) follows two complete attempts including the scoreboard. A fresh profile banked 2,411, with two transitions, then retried with R after about two seconds on the board. The key event reached the first drive callback in 1.8 ms, excluding display latency. The second launch waited 26 frames before accelerating so the ghost would stay visible. It matched the first score, with two links and no recorded impacts. The 445-pose ghost was active for 1,727 of 1,803 retry frames. It fades near the player and has no simulation role.

These are native player frames, sampled every second frame at a fixed 60 Hz simulation cadence. Encoding uses 30 fps. Audio was regenerated from telemetry through the game sound callback. Capture overhead is excluded from performance claims. [Movie log](Movie.txt)

In a separate [persistence test](Persistence.txt), a new process loaded the previous 2,411-point record and all 445 samples. A longer delay triggered the pilot’s reverse recovery. The retry still finished with 2,449 points. The [results screen](Delta.jpg) shows how a 29-point gain at the weir helped offset losses at the quay and west switch.

## Medal calibration

| Route | No handbrake | Drift inputs | Duration | Bronze / silver / gold |
|---|---:|---:|---:|---:|
| Factory Flow | 2,704 | 3,402 | 27.96 s | 1,250 / 2,350 / 3,300 |
| Riverside Rhythm | 947 | 2,411 | 29.61 s | 750 / 1,550 / 2,350 |
| Forest Descent | 1,106 | 3,175 | 35.13 s | 950 / 2,000 / 3,100 |
| Svit Works Full Run | 4,755 | 9,012 | 89.41 s | 3,600 / 6,300 / 8,800 |

The two automated profiles used the Vela 240. The first ran the motor and course in the player at startup with the handbrake suppressed. It still slides under steering and throttle, particularly in the yard. The second drove rendered runs with handbrake inputs enabled. Bronze sits below the first profile and gold within about 2–3% of the second. Silver rewards partial execution. Factory is the shortest at this pace. Forest includes the climb so the full route can start the descent at the timber landing without a teleport. The full run carries momentum into both handoffs, so the scores differ from the sum of standing starts.

These are initial thresholds from automated driving. Human difficulty, controller feel and the RS medal balance still need playtesting.

## Test coverage

[Native checks](Checks.txt) · [Raw telemetry](Telemetry.zip) · [Reproduction steps](../../Tools/Wave/README.md)

The QA build queued number keys through the Input System, then supplied steering, pedal and handbrake values to the normal driving loop. No position playback or mid-route resets were used to drive the car. A separate [school smoke test](School.jpg) entered with 9 and reached Hold. Synthetic state checks covered all four school steps. The school recorder initially assumed a ghost existed outside mastery. It now tolerates an absent ghost and waits for keyboard entry before recording.

Other checks cover ordered progress, invalid IDs, timeout and retry state, repeated approaches, stationary oscillation, missed clips, contact, sustained handbrake, grip and spins, inclusive medal thresholds, unfinished saves, lower scores, pose persistence and tune isolation.

Both archives passed integrity tests. The macOS application is universal arm64 and x86-64 and passed local signature verification. Windows x64 was built on macOS and has not been run on Windows. The cross-build logged unsupported ray-tracing shader warnings. Both production assemblies include mastery and exclude the pilot, recorder and test harness.

## Rendered route pacing

| Native run | Mean fps | p95 frame time | Peak frame time | Links |
|---|---:|---:|---:|---:|
| [Forest](Forest.jpg) | 59.9 | 17.22 ms | 37.11 ms | 0 |
| [Factory](Factory.jpg) | 59.9 | 17.42 ms | 33.07 ms | 1 |
| [Riverside](Ghost.jpg) | 60.0 | 17.68 ms | 32.45 ms | 2 |
| [Full results](Full.jpg) | 60.0 | 17.72 ms | 32.71 ms | 3 |

The native QA player ran solo at 1280 × 800. The stopwatch measured real frame intervals, excluding the first 120 frames of each stage and five frames on either side of screenshot requests. The simulation used a fixed 1/60 s per rendered frame. No impacts or gravel appeared in the four driving traces. The fresh-profile run finished all 15 sectors in order with continuous ticks. The recorder samples ghost visibility before the render update, so the first frame can report the newly created mesh as active even when there is no record. The linked Riverside image comes from the separate ghost replay.
