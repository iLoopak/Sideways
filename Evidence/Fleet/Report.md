# Machines with character

[Interactive fleet, gameplay and steering traces](Fleet.html) · [Lineup](Lineup.jpg) · [Garage controls](../../README.md) · [Test instructions](../../Tools/Fleet/README.md)

## Driving notes

- [Pico 13](Pico.mp4) weighs 875 kg with 2.27 m between the axles. Its short rack and low inertia make it easy to rotate. It reached the highest peak angle in the long test. Use less lock in the carousel.
- [Regent 30](Regent.mp4) weighs 1,610 kg with a 2.96 m wheelbase. It takes the longest to get sideways and needs the most braking room. Its lower peak angle made it the steadiest in the same slalom.
- [Strix GT](Strix.mp4) weighs 1,340 kg with a 2.72 m wheelbase. It sustains the deepest powered arc and takes the longest to catch. Lifting earlier at the west switch kept it off the wall.

### Identical flat-pad inputs

| Model | 0–60 km/h | 60–0 | Initiate | Sustained angle | Catch | Reverse drift direction |
|---|---:|---:|---:|---:|---:|---:|
| Vela 240 | 3.039 s | 11.21 m | 0.850 s | 35.91° | 0.628 s | 0.972 s |
| Pico 13 | 3.300 s | 10.79 m | 0.717 s | 43.01° | 0.611 s | 0.950 s |
| Regent 30 | 3.272 s | 11.99 m | 1.006 s | 29.25° | 0.611 s | 1.033 s |
| Strix GT | 2.167 s | 10.60 m | 0.661 s | 46.15° | 0.678 s | 0.956 s |
| Vela RS | 2.578 s | 11.21 m | 0.739 s | 43.64° | 0.667 s | 0.967 s |

The .NET tests compile the 180 Hz production motor on level, unobstructed pavement. Acceleration starts from rest. Braking starts at 60 km/h with the throttle closed, then continues into reverse. All five reached 18.5 km/h in reverse after three seconds. Steering tests start under full power, turn right at 1.4 seconds and either hold until 10 seconds, countersteer for 0.45 seconds at 3 seconds, or turn hard left at 3 seconds. Initiation and reversal use 15° of slip, and catch measures the time to return below 5°. The Pico’s reversal advantage over the Strix is small. A separate 30-minute simulated slalom per profile stayed finite, below 69° peak slip, with at least 484 direction changes.

[Measurements](Measures.csv) · [30 Hz traces](Inputs.csv) · [Legacy handling](Handling.txt)

Garage bars are relative estimates. Acceleration uses peak force divided by mass, grip sums axle coefficients, agility uses rack speed, steering lock and front leverage over yaw inertia. Stability uses yaw inertia and retained rear grip divided by rack speed. Difficulty combines acceleration, agility and rear breakaway. These are comparison aids, not physical measurements.

## Native tests

| Profile | Factory Flow | Riverside Rhythm | Forest Descent | Full run | Full time |
|---|---:|---:|---:|---:|---:|
| Vela 240 | 3,402 | 2,411 | 3,175 | 9,012 | 89.41 s |
| Pico 13 | 2,976 | 2,729 | 3,061 | 8,832 | 88.69 s |
| Regent 30 | 3,161 | 1,866 | 2,928 | 8,213 | 89.68 s |
| Strix GT | 3,276 | 2,137 | 3,561 | 8,991 | 86.79 s |
| Vela RS | 2,363 | 2,328 | 3,379 | 7,994 | 93.73 s |

The table covers 20 accelerated simulations at startup inside the macOS QA player using the actual valley collision solver and mastery rules. The automated driver adjusts its inputs per car. Full-lock Vela inputs initially missed the carousel exit in both Pico and Strix. Carousel steering and power were 76% and 100% in Pico, 92% and 100% in Regent, and 92% and 76% in Strix. The RS made contact in Factory and the full run. Each new car finished every line without a registered impact. The original thresholds remain. All three reached silver or better on every line with this driver. Human gold difficulty still needs testing.

In separately rendered Riverside sessions the player used keyboard events for Pico and Strix, a virtual gamepad for Regent, and the normal 6 shortcut. Steering and pedals came from the feedback driver. All three scored two links. The 14-second clips show continuous gameplay from seconds 4–18 of each attempt at 1280 × 800, sampled every second frame at a fixed 60 Hz simulation cadence. Audio was regenerated from telemetry through the production sound callback. The clips exclude the results screen and start sequence.

The harness tested the locked RS, saved-ID fallback, selection confirmation, wheel positions and radii, event restart after a change, separate records and incompatible ghosts. A second process restored Strix. The legacy events and school received entry checks. The Summit unlock check used synthetic bronze points. These tests do not establish human controller feel or Windows runtime compatibility.

[Native checks](Checks.txt) · [Timing comparison](Matched.txt) · [Raw traces](Telemetry.zip)

### Geometry and performance

[Export checks](Geometry.txt) verified all 12 new wheel arches against the vehicle specs. Collision still uses the valley’s three-disc approximation. Outer rim lips extend 4–7 cm beyond the disc width, and cosmetic end details extend up to 9 cm beyond the disc envelope. Skid marks and smoke originate at the rear wheel transforms.

The final Vela 240 repeat matched all 5,401 Wave 5 samples through 16,200 steps, including controls, camera, contact and scoring. Both Vela handling reports matched the legacy text exactly. On Apple M2 at 1280 × 800, the original 90-second scene replay averaged 59.9 fps with a 17.91 ms 95th percentile frame time. The fleet build averaged 60.0 fps with a 17.45 ms 95th percentile. Worst frames were 41.12 and 39.98 ms respectively. The difference is small enough to treat as run-to-run variation.

The universal Mac build passed local signature verification. Both archives passed integrity checks and their assemblies exclude QA drivers. Windows x64 cross-compilation emitted unsupported ray-tracing shader warnings. No Windows gameplay test was performed.

[Separate Riverside frame timings](Pacing.txt) were measured in the windowed native QA app at the same resolution with VSync and no video readback. The first 120 frames and five frames on either side of four screenshot requests were excluded. The Pico averaged 59.9 fps, Regent and Strix 60.0 fps. Their p95 intervals were 17.66, 17.53 and 17.50 ms respectively. All three reproduced the filmed scores without impacts.
