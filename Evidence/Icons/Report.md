# SIDEWAYS · Icons of the Road

[Side elevations](Profiles.svg) · [Wave 8 and 9 pairs](Comparison.jpg) · [First study](Study.jpg) · [Final sheet](Contact.jpg) · [Garage lineup](Screens/Lineup.jpg) · [Native movie](Drive.mp4) · [Impact and retry](Panels.jpg)

In the comparison each car has two rows, original first. Columns show front three-quarter, side, rear three-quarter, Orbit and the garage. The first three use fixed inspection angles in the native player. The last two use production views. The [screens folder](Screens) includes individual 1280 × 800 images. The vector side elevations project the actual exported triangles at common scale.

| Car | Design | Complete triangles, old → new | Minimum sampled arch margin |
| --- | --- | ---: | ---: |
| [Vela 240](Screens/240-garage.jpg) | Shallow deck wing, paired rectangular lamps, offset cream flash, seven spokes | 12,932 → 23,674 | 24.1 mm |
| [Vela RS](Screens/RS-garage.jpg) | Lower greenhouse, flared returns, four projector lamps, tall wing and bronze forks | 12,932 → 25,958 | 24.1 mm |
| [Pico 13](Screens/pico-garage.jpg) | Upright hatch, ivory chequered roof, round lamps, six broad rally spokes | 31,640 → 23,756 | 23.2 mm |
| [Regent 30](Screens/regent-garage.jpg) | Long four-door profile, bright vertical grille and fourteen-blade turbines | 33,740 → 25,936 | 22.9 mm |
| [Strix GT](Screens/strix-garage.jpg) | Low canopy, bridge slats, swept blade lamps, copper split spokes | 33,088 → 23,722 | 23.7 mm |

The first native pass exposed squared-off corners, glass that washed out, a filler cutting into an arch and the Regent stripe through its number. Revised the ends, lamp insets, glass response, graphics and trim. A further pass deepened the wheel wells and limited shell-only pitch and roll to 32 mm estimated travel at the axle. The wheel test samples the imported tyre vertices, both axle pairs, seven steering positions through ±0.76 radians and ten combinations of pitch and roll against the design opening with a 5 mm allowance. All anchors and radii passed. No visible interference in the reviewed poses. This is a sampled clearance check, not an exhaustive triangle intersection proof.

All model geometry and liveries are original. [Blender source and export instructions](../../Tools/Icons/README.md) describe the finish codes and the ten editable scenes. Opaque shaded glazing simulates sky and horizon reflections. There is no modeled cabin. Lamp lenses use the existing daylight renderer. Civilian substitutions omit competition graphics and retain brake and indicator objects. Bodywork previously computed bent points but uploaded the original positions. It now uploads the bend, carries smooth normals through subdivision and darkens damaged optics while retaining the pristine source for repair.

## Native inspection

The silent 40.3-second movie contains five scripted sequences in garage order, captured from a separate macOS QA bundle at 60 simulation frames per second with every other frame encoded. Each sequence uses an inspection camera for steering, the unmodified gameplay camera for the run into traffic, then close views of the actual impact and the repaired car after retry. The closeups hold simulation time. This is a captured test sequence, not a human playtest or a real-time benchmark. [Player observations](Inspection.txt) record impacts at 13.55–16.76 m/s and the original mesh and power restored for every car.

All five complete exhibits total 123,046 triangles, down from 124,332. Each is one combined mesh in the garage and one body plus four moving wheels in gameplay. Orbit sampled 77 scene draw calls with each vehicle before and after. The Vela 240 scene went from 1,097,278 to 1,129,504 submitted triangles across render passes. Raw fleet resources grew from 2,929,600 to 5,239,664 bytes with packed normals and a separate RS. At 28 bytes per vertex and four per index the combined exhibit buffers are approximately 11.27 MiB, excluding engine overhead and other instances. This estimate is not a GPU memory trace. No additional vehicle material passes or distance LODs were introduced.

## Regression and pacing

Apple M2, Metal, Unity macOS at 1280 × 800. Wave 8 reference d944b7b with backlog-only d5ba01e. Each replay ran separately without video encoding or simultaneous builds. These are elapsed frame intervals in the existing capture harness with warmup and screenshot exclusions, not pure GPU times. The numbers are single runs subject to OS scheduling.

| Riverside | Mean ms, old → new | p95 ms, old → new | Contact ms, old → new |
| --- | ---: | ---: | ---: |
| Clean | 16.97 → 16.81 | 18.19 → 17.77 | — |
| Glance | 16.68 → 16.67 | 18.39 → 17.76 | 24.85 → 17.01 |
| Heavy | 16.68 → 16.67 | 17.96 → 17.80 | 17.41 → 16.40 |

[Traffic](Traffic.txt) matched all 3,093 rows excluding elapsed time. The clean segment still had a 50.05 ms outlier (50.01 ms before). The heavy segment peaked at 22.07 ms. All [80 checks](Checks.txt) passed, including repeated contact, pristine mesh restoration, seed, virtual input, record isolation, incompatible ghosts, unlocks and return to the original modes. [Vela handling](Handling.txt) matched the Wave 8 output byte for byte. Vehicle, Motor, scoring and saved IDs are unchanged.

[Route comparison](Matched.txt) covered 5,401 samples over 16,200 physics steps with zero resets. A second comparison of every CSV column except elapsed milliseconds found zero differences in either replay, including all three camera coordinates, particle counts, control inputs and scores. The [four raw traces](Telemetry.zip) are included for repeatable comparison.

| Route, 90 seconds | Wave 8 | Wave 9 |
| --- | ---: | ---: |
| Average FPS | 59.9 | 59.9 |
| Mean interval | 16.68 ms | 16.68 ms |
| p95 | 18.71 ms | 17.58 ms |
| p99 | 19.57 ms | 17.98 ms |
| Maximum | 35.96 ms | 49.99 ms |

The route's worst frame increased even though the mean was unchanged and both percentiles improved. These runs cannot establish the cause of the outliers. [Original draw samples](Baseline.txt) and [new samples](Inspection.txt) include transient counters from garage transitions. The draw comparison above uses settled Orbit samples.

## Release

Both Ship builds succeeded after removing QA scripts and the inspection HUD hook. The two production assemblies contain the RS rim reference and lack the test environment marker. Both local ZIPs passed integrity tests. The universal macOS app and the unpacked copy passed strict deep signature verification. This is a local ad-hoc signature without notarization. Launched Builds/Mac/Sideways.app via Launch Services and confirmed Unity, Metal and scene initialization on M2 without a logged startup exception. [Release details and archive hashes](Release.txt).

Screens and input checks came from automated native QA. No separate human window inspection or physical controller test. Windows x64 was cross-built only. Unity reported warnings for unsupported ray-tracing shader compilation on the build host. The fleet uses the rasterized Svit/Valley shader.
