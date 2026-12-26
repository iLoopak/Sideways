# Svit Works · environment and handling revision

[Compare the views](Compare.html) · [Updated production camera footage](Valley.mp4) · [Flat-pad telemetry](handling.txt) · [First valley session](first-valley-session.txt)

## Driving

The Vela used to stay near 40° of slip even seven seconds after centering the wheel at full throttle. Rear grip now returns progressively as steering unwinds. Pointing the wheels into the slide accelerates the recovery. Brake and handbrake pressure build and release over time. Speed changes the rate of steering input, and front lock has a mechanical limit. Body pitch, roll and camera distance settle independently so a hard correction does not snap the view.

The following figures come from the game motor on a flat, unobstructed pad. Full throttle starts at rest, steering starts at 1.4 seconds, and recovery starts at 3 seconds. Countersteering applies 70% opposite lock for 0.45 seconds. Recovery time measures the final excursion above 5° of slip. Steady angles are magnitudes at 10 seconds.

| Measure | 240 | RS |
|---|---:|---:|
| Unwind to neutral | 0.744 s | 0.733 s |
| Countersteer | 0.650 s | 0.661 s |
| 20% steering | 1.37° | 1.45° |
| 50% steering | 16.93° | 19.79° |
| Full steering | 35.91° | 43.64° |
| Stationary handbrake and steering | 0° | 0° |

Each tune also completed 324,000 consecutive simulation steps, representing 30 minutes at 180 Hz. The input swept through opposite bends with varying throttle and occasional handbrake applications. The 240 covered 31.17 km and the RS 34.80 km. Neither exceeded 63° in this sequence. The flat-pad tests bypass the scenery, collision response, graphics and challenge scoring. This is accelerated simulation and cannot establish how long a human would choose to play.

Run `dotnet run --project Tools/Handling --disable-build-servers` with .NET 8 and the Mac build present. The project includes the current Motor.cs and references UnityEngine.CoreModule from that build. The pad substitutes a flat surface for Valley.

## Environment

The yard now has a parked forklift, pallet stacks, industrial cooling units, pipework, bay signs, concrete joints, and worn painted markings. The stone riverbank, guardrail verges, drainage channel, retaining wall, leaf litter and bend signs follow the road. Procedural branch sprays cast shaped shadows, and a world-space mask darkens ground contact. Tree placement accounts for the projected canopy at the elevated camera angle. Rubber deposits and smoke now respond to sustained slip.

## Standalone verification

The first 180-second macOS session at 1280 × 800 on Apple M2 averaged 59.83 fps across 10,771 frames, with p95 17.57 ms and p99 17.72 ms. It preceded the last countersteer adjustment, tire trails and verge corrections. Each session runs nine ten-second sequences with the 240, then repeats with the RS. Resets separate the sequences. Some inputs intentionally lead to contact. The scripted descent uses lookahead steering, while the other sequences use fixed inputs. The harness extends challenge timers to isolate handling. Scores in this run are diagnostic only.

The [final run](final-valley-session.txt) averaged **59.86 fps** across 10,775 frames at 1280 × 800. The median was 16.67 ms, p95 17.57 ms and p99 17.72 ms. Unity frame intervals include occasional screenshots and other build work on the Mac. They do not measure display latency. Neither tune touched the barriers in the two downhill sequences. The faster riverside test reached 91.7 km/h, and the final RS circle spent 8.1 of its 10 seconds between 15° and 65° above 5 m/s. The scripted west-yard and exit tests still produced collisions. Negative gap samples record penetration before correction.

Recalculate with `python3 Tools/valley-report.py Evidence/valley-run.csv` using the [frame trace](valley-run.csv). The optional harness is stored in Tools/ValleyRun.txt outside the shipped game. In a separate QA project copy, include it as Assets/Drive/Replay.cs, use Ship.Mac and launch with SIDEWAYS_TEST set to the absolute path of a test directory containing a file named time with the value 180. For the silent movie, use 29 and create an empty file named film. The capture uses a fixed 30 Hz timestep and cuts between five sequences. The previous and updated stills come from separate drives with slightly different framing.

The Windows x64 package built and passed archive checks on macOS. Runtime testing was on Mac using scripted inputs. Physical-controller feel, long human sessions and Windows frame pacing remain unverified.
