# SIDEWAYS  /  Riverside Traffic

[Watch the three drives and repair](Traffic.mp4) · [Inspect matching panels](Compare.html) · [See the repaired car](Repaired.jpg)

Choose **0** or **Pit Lane → Route → Riverside Traffic**. Cross six ordered marks westbound in 31 seconds. Stay right for the first oncoming car, then move left to pass the slower sedan and come back right. You can also follow it to the finish. **R / Y** repairs and restarts. In free drive, **T / X** toggles traffic practice at the hub.

## What changed on the same road

The native Mac player ran a Vela 240 from the same start against seed 7301 each time. The scripted driver changed the passing clearance or approach speed to produce each contact and drove through the finish without repositioning. Speeds are relative to the other car at the contact, in m/s.

| Drive | Normal / tangential | Incidents | Deduction | Power left | Time | Score |
|---|---:|---:|---:|---:|---:|---:|
| [Clean overtake](result0.jpg) | — | 0 | 0 | 100% | 12.33 s | 1,130 |
| [Right front scrape](result1.jpg) | 0.71 / 7.49 | 1 | 29 | 100% | 12.32 s | 871 |
| [Frontal impact](result2.jpg) | 11.35 / 0.00 | 1 | 337 | 74% | 26.90 s | 318 |

The clean and glancing runs earned 26.6 and 26.8 style points. Touching the lead car also forfeited the 230-point clean pass. The heavy run lost time and earned no style. Only finishes save a best, under `svit.traffic.v1.7301.<car>`. Existing events, school, mastery, records and ghosts remain outside the traffic simulation.

## Contact and repair

The 180 Hz solver checks the selected car's three discs against civilian footprints and solid scenery. The response uses relative velocity and the contact lever arm. Each obstacle remains latched until the gap exceeds 0.5 m for 36 consecutive ticks. A sustained 720-tick overlap counted once. A second hit after separation counted again.

Scuffs follow the panel surface. Harder hits compress nearby bodywork and can damage lamps. Power loss depends on the panel and normal speed, capped at 32% cumulative. In a separate straight launch test the Vela reached 6.534 m/s in one second undamaged and 4.906 m/s after an 11 m/s frontal hit. Tests checked deformation, pristine mesh restoration, bounded power and repair across all five cars.

## Scope of verification

[Native assertions](Checks.txt) · [Frame pacing](Pacing.txt) · [Legacy replay](Matched.txt) · [Handling](Handling.txt) · [Raw telemetry](Telemetry.zip) · [Reproduction steps](../../Tools/Traffic/README.md)

Five riverside and three forest cars follow closed lanes, slow for turns and react to headway and player obstruction. They stay on their paths during impacts. The player receives the collision impulse. This is a fixed civilian flow with no rival AI. Practice omits placements within 38 m of the starting car.

The instrumented native player used virtual keyboard and gamepad events for menus, toggles, entry and retry. Compatibility checks used isolated save fixtures. The video samples every second driving frame at 30 fps. The audio was reconstructed from telemetry with the game's mixer. The comparison viewer switches the mesh at one frozen post-contact pose, retaining the incident HUD. Only detail views use a closer test camera. The uninstrumented releases exclude the driver and fixtures. Windows x64 was cross-built on macOS and has not been played on Windows.

## Timing on Apple M2, Metal, 1280 × 800

Across the recording and timing runs, 3,093 frames matched in every logged field except elapsed wall time. The separate timing pass excludes warm-up and still capture windows. It includes contact frames.

| Run | Mean fps | p95 frame | p99 frame | Worst frame |
|---|---:|---:|---:|---:|
| Clean | 59.5 | 17.60 ms | 18.24 ms | 50.26 ms |
| Glance | 59.6 | 17.53 ms | 17.87 ms | 66.12 ms |
| Impact | 59.9 | 17.75 ms | 18.23 ms | 36.20 ms |

The two collision runs had their longest frame on first contact. The current mesh subdivision runs synchronously. A brief hitch is possible as the panel changes. The clean drive also had isolated slow frames. These measurements include the instrumentation and represent one pass on this Mac.

With traffic off, all 5,401 gameplay and camera states matched revision 0881303 across 16,200 physics steps with zero resets. Both runs averaged 60.0 fps. The 95th percentile changed from 17.45 to 17.47 ms. The two legacy Vela handling reports also reproduced the prior output byte for byte.
