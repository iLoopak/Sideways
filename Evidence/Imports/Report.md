# Ten cars · Wave 12

[Garage](Screens/Lineup.jpg) · [Old and new in matched views](Compare.jpg) · [Profiles](Profiles.jpg) · [Steering, damage and repair](Panels.jpg) · [Native footage](Panels.mp4)

In **Garage** or the pre-run car selector, use left/right to cycle through the ten cars, up to switch to the lineup and Enter or A to select. Both rows are clickable. The original five retain their IDs and handling. Vela RS keeps its unlock. The five additions are immediately playable.

## Source and art review

Nami S, Runa 16, Flint 8, Dvor 32 and Vesper R derive from **AI-generated Tripo Studio H2.5 Free Outputs**. The [manifest](../../Tools/Imports/manifest.json) preserves prompts, public source IDs and URLs, checksums and generation details. [Terms, disclosure and conversion instructions](../../Tools/Imports/README.md). No new jobs or credits were used. All five local GLB checksums matched. The originals stay in the ignored source folder. The converted assets are non-exclusive and third-party rights still apply.

Blender inspection exposed a detached duplicate nose on Flint, a badge-like emblem on Dvor and fused or irregular wheels on all five. The conversion removes the detached piece, recesses the badge area under a new slatted grille and rebuilds all wheels. I found no remaining readable brand in the reviewed game views. This is a visual review only. The first native pass showed missing glass, intrusive headlamp housings and unsupported pipes. The revised pass adds fitted screens, pillars, smaller optics, heat shields and sills. I shortened Vesper’s rear lamp housing after a clearance check. Close views still show generated waviness around panel seams and intakes, especially on the Vesper rear diffuser and Nami nose. The fitted glass is shaded opaque. The exhaust outlets are modeled, with the original tire smoke system unchanged.

## Mesh and material budget

| Car | Input triangles | Body | Each wheel | Complete | Source assets after conversion |
| --- | ---: | ---: | ---: | ---: | ---: |
| Nami S | 502,716 | 18,624 | 1,548 | 24,816 | 3.13 MB |
| Runa 16 | 502,166 | 18,643 | 1,380 | 24,163 | 3.47 MB |
| Flint 8 | 496,398 | 19,168 | 1,380 | 24,688 | 3.60 MB |
| Dvor 32 | 502,672 | 18,789 | 1,524 | 24,885 | 3.33 MB |
| Vesper R | 502,970 | 18,236 | 1,500 | 24,236 | 3.56 MB |

[Binary audit](Budget.txt) · [Runtime mesh and repair log](Geometry.txt)

The five sources total 153,014,448 bytes. Their game inputs total 17,096,468 bytes. Each source used one material with three 4K images. The game uses one mapped material per body, a 2048² color atlas and a 1024² packed normal XY, roughness and metallic map. The original valley shader handles wheels and trim. The five moving parts use the same renderer count as the original cars, with each complete static garage model combined into one draw per pass. The triangle allowance above 24,000 keeps the rim profiles, wheel housings and glass silhouettes. Every model remains below the original Regent triangle count. No separate LOD was needed for the showroom and single player. Traffic and rivals retain their original meshes.

Opening the ten-car studio raised reported Unity allocations from 132.88 to 171.73 MB in the capture run. The new combined garage meshes accounted for 14.73 MB. Unity reported zero for texture object memory in this player, so that counter cannot establish GPU residency. At 8 bits per pixel with mipmaps the two maps would use approximately 6.67 MiB per vehicle. The timed routes sampled 181.26–181.75 MB allocated. Mean scene draw counters ranged from 209.1 to 210.0 and peaked at 459. Individual samples sometimes reported zero or doubled counts. Treat these as frame recorder observations. The matching stationary views commonly showed 78 draws on both original and new cars.

## Driving checks

[Native route checks](Checks.txt) · [Maneuvers](Fleet.txt) · [Freight bench](Freight.txt) · [Telemetry](Telemetry.zip)

All five completed the native Freight Loop through keyboard, mouse and virtual gamepad selection. Each registered five sectors, a medal, a per-car record, a successful retry and a relaunched car, route, best, splits and ghost. None recorded an impact, gravel step or restart during the measured run. The driver submitted inputs at 60 Hz to the same 180 Hz motor. Each profile also underwent 30 simulated minutes on the separate maneuver bench. This was scripted testing without a physical controller or human evaluation. The footage uses inspection cameras for steering and panel comparisons and normal gameplay views for the approach to impact. The edit joins separate scripted cases at 30 fps without audio.

| Vehicle | 0–60 km/h | 60–0 m | Sustained angle | Freight time | Points |
| --- | ---: | ---: | ---: | ---: | ---: |
| Nami S | 2.63 s | 10.96 | 39.73° | 29.41 s | 2,263 |
| Runa 16 | 3.26 s | 10.68 | 20.44° | 29.74 s | 2,645 |
| Flint 8 | 2.52 s | 12.17 | 44.04° | 29.40 s | 1,857 |
| Dvor 32 | 3.14 s | 11.54 | 32.82° | 29.74 s | 1,955 |
| Vesper R | 2.26 s | 10.52 | 44.71° | 29.17 s | 1,882 |

## Frame pacing and compatibility

Apple M2, Metal, 1280 × 800. Each Freight timing includes all logged intervals after the launch input through the result, without mid-drive captures. The control is the retained Wave 11 native player driving the Vela 240. The new QA fixture also records draw calls and periodically samples allocated memory.

| Run | FPS | Mean ms | p95 ms | p99 ms | Worst ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Nami S | 52.51 | 19.05 | 33.26 | 46.69 | 63.49 |
| Runa 16 | 44.86 | 22.29 | 43.52 | 62.97 | 100.44 |
| Flint 8 | 46.21 | 21.64 | 43.69 | 58.41 | 83.55 |
| Dvor 32 | 50.08 | 19.97 | 35.19 | 50.57 | 69.14 |
| Vesper R | 49.45 | 20.22 | 42.21 | 50.90 | 61.16 |
| Wave 11 control | 56.07 | 17.84 | 33.21 | 36.54 | 51.27 |
| Runa repeat | 54.54 | 18.34 | 27.10 | 33.77 | 45.20 |
| Wave 11 control repeat | 54.76 | 18.26 | 28.71 | 34.34 | 49.90 |

[Recorded intervals](Pacing.txt) · [Legacy replay](Matched.txt) · [Traffic](Traffic.txt) · [80 checks](TrafficChecks.txt) · [Summit Duel](Duel.txt) · [Handling](Handling.txt)

Frame pacing was inconsistent. Runa's slowest first pass included a 100.44 ms stall. The consecutive reruns differed by 0.08 ms on average, with Runa repeating its physics time and score. This comparison involves different cars and the host load varied. It cannot isolate GPU cost or establish a locked 60 fps. The 90-second legacy run averaged 59.2 fps, 16.89 ms mean, 17.72 ms p95, 32.61 ms p99 and 35.14 ms worst. Prior p99 was 18.69 ms. The established comparator omits warmup and screenshot windows for timing.

The 5,401 legacy gameplay and camera samples and 3,093 traffic states matched Wave 11. All 80 traffic checks passed. Both Vela handling outputs matched byte for byte. Summit Duel repeated the 764 / 673 / 699 classification, driver metrics and times. New vehicles were verified end-to-end on Freight Loop. No all-car, all-route medal sweep was performed.

## Shipping

[Signatures, architectures, hashes and startup](Release.txt). The production Mac Universal app was launched on Apple silicon and signed ad hoc. Windows x64 was cross-built. No physical Windows runtime, Intel Mac, notarization or physical controller verification.
