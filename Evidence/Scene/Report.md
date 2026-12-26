# Svit Works · environment pass

[Compare nine camera positions](Compare.html) · [Watch the 90-second drive](Route.mp4) · [Raw timing results](Timings.txt) · [Player telemetry](Telemetry.zip)

The opening yard had uniform gray surfacing, the pass hid its slopes behind a continuous canopy and sustained slip produced two smooth white ribbons. The revised route follows a mill loading pad and a sheltered pallet store into a rocky stream cutting, then turns at the timber landing.

- Rainfall accumulation and a single drainage incision pass shape chunked slopes. The stream follows an authored channel. Near samples use one-metre spacing with coarser outer slopes. Shared edge samples and fixed resolution avoid runtime LOD transitions.
- Flow, slope and distance from the road blend soil, grass and rock. The asphalt uses aggregate normals, roughness variation and polished tracks. Directional lighting, ambient ground bounce and wavelength-dependent haze retain the same sun angle. Window shading projects a second layer behind the panes.
- Wheel contacts lay joined tyre strips. Slip, speed, load transfer and surface determine smoke and dust. A separate shoulder test produced up to 28 particles. The main route stayed paved at the car centre.

## Native comparison

Apple M2, macOS Metal, 1280 × 800, PC URP, High, 2× MSAA, 60 fps target. Automated controls ran at 60 Hz with three physics steps per frame. Stopwatch intervals omit the first two seconds and six frames per PNG capture. These capped measurements do not establish uncapped GPU headroom.

| Measurement | Original | Revised |
|---|---:|---:|
| Mean frame time | 16.69 ms | 16.68 ms |
| 95th percentile | 17.61 ms | 17.49 ms |
| 99th percentile | 17.87 ms | 17.72 ms |
| Peak frame time | 46.08 ms | 38.52 ms |
| Mean fps | 59.9 | 59.9 |
| Smoke-heavy orbit, 95th percentile | 17.59 ms | 17.53 ms |
| Forest pass, 95th percentile | 17.59 ms | 17.49 ms |
| Peak live particles | 156 | 247 |

All 5,401 logged samples matched across steering, throttle, brake, handbrake, vehicle position, speed, slip, yaw, clearance, contact, score, links and camera position. Both reached 690.7142 points with one transition, no resets and no collisions. The 180 Hz handling regressions for both cars matched the prior output exactly. Motor, score logic, control mapping, camera pose and collision resolution are unchanged. Timed events and physical controllers were not independently replayed.

The native scene check found 1,611 matching vertices across nine terrain boundaries with zero position and normal deltas, all 179 endpoints matched at the factory boundary, and at least 0.3299 m of clearance under the pavement across 2,285 mountain samples. The checks sample geometry and the driven route, not every possible contact.

The video uses 2,700 uninterrupted native player frames, captured every second simulation frame. Audio was regenerated from the trace with the game's synthesis code to keep it synchronized. The movie precedes a final mesh subdivision at the factory terrain join. The gallery and timings use the final geometry. No overlays or camera cuts were added.

The elevated view favors localized drainage, soft shadows and surface shading. The pass uses no full volumetric fog, heat refraction, live reflection probes or iterative hydraulic simulation. Existing Blender models are reused. Windows was cross-built on macOS and requires a Windows playtest.
