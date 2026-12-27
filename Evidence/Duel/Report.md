# Finish With Style · Summit Duel

[Uncut native race](Summit.mp4) · [Contact sheet](Contact.jpg) · [Test instructions](../../Tools/Duel/README.md)

From **Play**, select **Summit Duel**. Choose Club, Sport or Pro with left/right or the Field row. All five player profiles work, subject to the existing RS unlock. The race uses the existing 194-to-30 m Summit road coordinates, ten ordered stripes and three amber apexes. The grid spreads cars across the road with the player in the centre. It does not change the terrain, handling, mastery, traffic or ghost definitions.

## Competition rules

- A three-second countdown holds all cars. Reach every stripe forward, within the beam, and finish by the earlier of 30 seconds or seven seconds after the first finisher. Missing a beam, reversing through it, missing time or going seven seconds without half a metre of new downhill progress means DNF. No recovery warps. Retry resets everyone.
- Highest positive net style among finishers wins. Ties use elapsed physics ticks then grid order. The live standings show the style order, with Q for qualified. The results list gross points, deductions, net points, finish times and DNF reasons. A field without a positive qualified score has no winner.
- All three use the same Judge. Credit requires new downhill progress, pavement, 10–56° of slip, speed above 5 m/s, forward velocity along the course, bounded yaw and 16 consecutive qualifying steps. Style is weighted by distance, speed, slip quality and change in angle. Passing close to an amber clip in a controlled slide earns 90. Opposite slides within eight seconds can add 65. Previously covered ground never pays again.
- The contact solver compares the closest of nine pairs of footprint discs, separates by mass share and applies a relative normal impulse. The driver contributing more closing velocity pays 18–126 style points. Comparable contributions penalize both. Rail contact uses the same cost curve. A penalty breaks the chain and suppresses scoring for a second. A pair must separate by over 0.5 m for 36 steps before rearming. Competitors brake in the run-off after qualifying and leave competitive contact calculations. There is no civilian traffic, panel damage or mechanical degradation here.
- Personal bests use svit.duel.summit.1 plus vehicle ID and field level. A positive qualifying result can improve the best even without winning. Equal scores retain the quickest elapsed ticks. The player can review other levels by changing Field on the grid.

## Drivers and validation

Iva drives the orange chequered Pico 13. Radek drives the purple Vela RS. Both use unmodified fleet motors with default assist, braking, reverse, handbrake and tyre limits. Driver reactions, a fixed phase seed, line variation, target pace and handbrake timing determine difficulty. They steer toward a road-relative lookahead point and respond to nearby cars. They leave space for a rotating leader, delay merging, brake when boxed in, and can back out before the stall timeout. No speed correction or scripted car transforms.

[Motor bench](Bench.txt) used the pass solver without the buildings in the valley below. Each field includes 15 races across the five player cars and three driver policies, with two rival starts each. Slide distance is credited route distance, not total distance traveled. Penalties count driver debits rather than distinct crashes.

| Field | Rival finishes | Mean slide | Clips | Links | Penalties |
| --- | ---: | ---: | ---: | ---: | ---: |
| Club | 30/30 | 13.54 m | 59 | 47 | 0 |
| Sport | 30/30 | 17.67 m | 52 | 43 | 1 |
| Pro | 30/30 | 23.15 m | 50 | 49 | 3 |

In the lift stress test, a Strix launched hard then slowed to 8, 9 or 10 m/s at four points. Before tuning, Radek had a penalty in each run. After tuning he finished ahead without a penalty in 11/12. In 5/12 neither the player nor Radek had a penalty anywhere in the race. The remaining cases include contact under abrupt speed changes. The overtake criterion only checks those two cars.

The bench also verified a first-place 16.283 s grip run losing with zero style, a 761-point timeout at nine gates, deterministic tie order and retry, wrong-way and skipped gates, no stationary or repeated-distance farming, repeated contact and rearming, and the same motor response for matching Pico inputs. The high-score DNF ranking case also uses an explicit synthetic scoreboard fixture.

## Native Sport result

| Driver | Car | Elapsed | Net style | Credited slide | Peak credited slip | Clips / links |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Player | Vela 240 | 17.456 s | 764 | 21.45 m | 38.39° | 3 / 2 |
| Radek | Vela RS | 16.878 s | 699 | 22.26 m | 32.40° | 2 / 2 |
| Iva | Pico 13 | 19.317 s | 673 | 22.48 m | 41.54° | 2 / 2 |

Radek triggered the seven-second cutoff. The Vela finished 0.578 s later and won with a 65-point margin. All three reached the tenth beam without deductions. The native QA driver supplied steering, throttle, brakes and handbrake at 60 Hz. The rivals updated inputs at the 180 Hz physics rate. The same scoring and penalty code applied to all three.

## Frame pacing and compatibility

Apple M2, Metal, 1280 × 800. The fixed-step capture harness uses a stopwatch for real frame intervals. The race measurement covers all 1,159 intervals from green to classification without screenshots during that span. Video capture ran separately.

| Test | FPS | Mean ms | p95 ms | p99 ms | Worst ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Summit Duel, isolated](Solo.txt) | 59.71 | 16.747 | 17.942 | 19.273 | 42.125 |
| [Initial duel, other player open](Pacing.txt) | 44.16 | 22.643 | 47.647 | 52.082 | 67.541 |
| [Wave 9 route](Matched.txt) | 59.9 | 16.68 | 17.58 | 17.98 | 49.99 |
| [Wave 10 route](Matched.txt) | 59.9 | 16.69 | 17.72 | 18.08 | 33.42 |

The initial test ran while the previous production startup check was still open and the host was busy. The isolated rerun used identical inputs and scoring after closing that instance. The comparison cannot assign every slow frame to a particular process. The isolated race still has a 42 ms outlier. The legacy route benchmark retains its existing warmup and screenshot exclusions.

All 5,401 legacy samples matched Wave 9, including inputs, vehicle state, scores, camera XYZ and particle counts. Only elapsed milliseconds differed. The route and traffic reference was a7b1c71.

[Traffic comparison](Traffic.txt) matched all 3,093 non-clock rows. [80 regression checks](TrafficChecks.txt) passed. The first traffic run overlapped the old startup player until the end of the clean stage. The isolated rerun averaged 59.4, 59.7 and 59.9 fps in the clean, glance and impact runs. The two contact frames measured 25.55 and 17.49 ms. [Both Vela handling outputs](Handling.txt) matched the Wave 9 file byte for byte. [Raw traces](Telemetry.zip) include both timings and the reference traces.

[Native checks](Checks.txt) cover route selection with mouse and keyboard, field selection and confirmation with a virtual pad, garage, countdown, victory, retry, pause, settings, resume, stalled DNF, relaunch with the old score intact, abandonment and traffic isolation. The silent 30.47 s movie is an uncut sequence of 914 frames from the macOS QA player, sampled at 30 fps from the 60 Hz simulation. It includes the menu, line-up, full race and final classification. No human driving or physical controller was tested. The 90 rival starts come from the motor harness. Native verification used Sport.

## Shipping builds

Both production builds used Ship with no replay fixtures present. The two managed assemblies contain Summit Duel and omit the QA environment marker and diagnostic methods. Both ZIPs passed integrity tests. The M2 launched the universal macOS app via Launch Services. Its startup log reached Metal and scene initialization without an exception. Both the local and unzipped app passed strict deep signature verification. The local signature is ad hoc, without notarization. Windows x64 was cross-built only. Unity warned about unsupported ray-tracing shader compilation on the build host. The game uses rasterized URP rendering. [Release checks and archive hashes](Release.txt).
