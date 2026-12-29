# Surface Identity · Wave 19

[Wave 18](../Joins/Report.md) at `2ccf257b` is on the left. The new surface pass is on the right. Every pair uses the Mac Metal player at 1280 × 800, the same quality, sky, view and fitted Runa 16. The continuous runs follow the normal elevated camera. The lower inspection camera is confined to the comparison build.

| Drive | Dry day | Night rain |
| --- | --- | --- |
| Factory and Brick Terrace, 827 m | [Stills](Hill1.jpg) · [Drive](Hill1.mp4) | [Stills](Hill5.jpg) · [Drive](Hill5.mp4) |
| Kilns and highland, 2,309 m | [Stills](Ridge1.jpg) · [Drive](Ridge1.mp4) | [Stills](Ridge5.jpg) · [Drive](Ridge5.mp4) |
| Both bridges, 1,328 m | [Stills](PortBack1.jpg) · [Drive](PortBack1.mp4) | [Stills](PortBack5.jpg) · [Drive](PortBack5.mp4) |
| Pavement, drain, tar, stone and bridge detail | [Close views](Close1.jpg) | [Close views](Close5.jpg) |

[Morning mist](Mist.jpg) · [Kiln Road cues](Sightline.jpg) · [Uncut film checks](Films.txt) · [Method](../../Tools/Finish/README.md)

## Finding the patina

Read the four columns in [daylight](Isolation1.jpg) and [rain](Isolation5.jpg) as Wave 18, road finish disabled, terrain finish disabled, contact shading disabled. These are diagnostic family removals. Each also disables the associated fine detail. They cannot assign a cost or a perceptual effect to an individual noise frequency.

The grey clouds over the lane disappeared with the road finish. The old shader stacked a broad dry tint, thresholded virtual repairs, branching dark cracks, normal and roughness variation and fine 47-cell-per-metre hash. The same marks followed the road under headlights. Grass had separate high-amplitude layers, while the bypass, quarry and river often reduced to almost uniform fields. Removing contact shade weakened the grounding of plants and structures. The baked car maps, lighting, camera, sky and post settings stayed fixed. The road detail came from world-space functions, so higher-resolution texture imports or a mip bias would miss the source.

## What changed

- [RoadSurface](../../Assets/Drive/RoadSurface.cs) rasterizes the authored edges once into two overlapping strips in one 2048 × 1024 R8 distance mask. It uses 0.5 m cells for broad placement. The first 5 m measure distance from the verge. The narrow kerfs and aggregate are evaluated in metres in [Finish.hlsl](../../Assets/Surface/Finish.hlsl). The GPU payload is 2 MiB with no mip chain. Upload discards the CPU texture copy. No new mesh passes or third-party assets.
- Fresh road, older work-yard mix, paired wheel polish, shoulder grit, quarry fines and saw-cut repairs have separate responses. Rain picks up the wheel runs and tar. The factory tire arcs, service covers, dynamic skids, road paint, storm drains, runoff and spray remain. The first quarry patch looked too rectangular, so the second pass narrowed the patch and broke up its kerf.
- Ground cover follows existing bank colours, slope, forest runoff, contact shade and verge distance. A second look at the estate prompted cut strips and irregular tufts. The retaining faces pick up stone bedding. Cast slabs, brick courses on selected facades and sheet roofs have separate joint scales. Pixel footprint fades the smallest grain and mortar in distant views. All three contact textures clamp and fade out over their last two metres. [Boundary math and centreline samples](Masks.txt) check the atlas overlap and existing coverage on these routes. Off-road coverage outside these paths remains unmeasured.
- In the [fixed dry crops](Samples.txt), the spread of 32 px block averages in 8-bit luma fell from 2.45 to 1.35 at the factory and 3.97 to 2.49 in the estate. It rose from 0.79 to 1.06 at the quarry and 0.76 to 1.71 on the bridge. These small samples illustrate the different directions of the changes. They are sensitive to the area selected.

## Native timing

Apple M2, Metal, 1280 × 800 window, 2× MSAA, same fitted Runa, route, inputs and sky. Each warmed player entered through the menu. The tests timed the full driving interval with readbacks and recording disabled. One player ran at a time. Estate pairs alternated control then revision three times per sky. Ridge dry used three sequential control probes before editing, then three revision probes. Remaining rows have one pair each. Values are Wave 18 → Wave 19. Repeated rows use the median of run statistics and the single largest interval in either set of repeats. Times are milliseconds. Memory is the median peak of Unity total allocated bytes sampled every 120 frames, in decimal MB.

| Drive | FPS | Median | p95 | p99 | Worst | Mean draws | MB |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Estate day | 59.925 → 59.944 | 16.674 → 16.672 | 18.369 → 17.982 | 19.655 → 19.137 | 53.789 → 51.279 | 126.7 → 126.7 | 222.03 → 222.01 |
| Estate rain | 59.926 → 59.927 | 16.686 → 16.678 | 18.041 → 18.314 | 18.737 → 19.854 | 50.494 → 53.003 | 128.1 → 128.1 | 222.02 → 222.02 |
| Ridge day | 59.967 → 59.960 | 16.679 → 16.659 | 18.215 → 18.151 | 19.067 → 19.026 | 56.231 → 95.886 | 116.2 → 116.2 | 221.77 → 221.74 |
| Ridge rain | 59.971 → 59.929 | 16.678 → 16.683 | 18.388 → 17.945 | 19.701 → 18.855 | 59.912 → 62.420 | 118.0 → 118.0 | 221.80 → 221.74 |
| Banks day | 59.987 → 59.983 | 16.694 → 16.692 | 17.920 → 18.242 | 18.783 → 19.164 | 32.619 → 31.291 | 126.3 → 126.3 | 221.84 → 221.82 |
| Banks rain | 59.957 → 59.941 | 16.668 → 16.660 | 18.094 → 18.036 | 18.871 → 18.957 | 38.425 → 45.121 | 139.6 → 139.6 | 221.84 → 221.78 |

[Per-run data](Pacing.txt) · [Control probes](BeforeProbe.txt) · [Revision probes](AfterProbe.txt). Compressed frame and trace CSVs accompany these summaries. Draw counters sometimes read zero or count two submissions together. Averages are more useful than isolated frame values. Unity allocation samples do not independently measure Metal texture residency or transient startup buffers. A capped run cannot establish GPU headroom. The largest p95 increase was 0.322 ms on the single daylight banks pair. Estate rain p99 rose by 1.117 ms.

### Hitches

All six dry probes peaked locally at frame 7,740, x 71.027, z 703.816. No focus change, screenshot, readback or collection coincided with the peak. Local p99 and max refer to frames 7,620–7,860 inclusive.

| Repeat | Local p99 | Local max | Elapsed inside camera render callbacks |
| --- | --- | --- | --- |
| A | 20.261 → 18.718 | 50.773 → 55.427 | 36.067 → 39.481 |
| B | 18.878 → 21.295 | 56.231 → 53.951 | 39.667 → 37.820 |
| C | 25.235 → 18.254 | 54.682 → 55.410 | 38.982 → 39.786 |

A second recurring delay five frames earlier sits mostly before input. At frame 7,740 the wait stays inside the camera callbacks, including on the rain pair. Wall timestamps cannot separate submission, scheduling and GPU work. The root cause remains open. Run A also had one 95.886 ms interval on the return at frame 11,043 near x −10.368, z 208.657. Of this, 78.405 ms fell between input and camera begin. It did not repeat in B or C. Near the previous estate stall, the largest interval across the 12 estate runs in the frame 2,542–2,602 area was 19.037 ms. Other estate intervals reached 53.789 ms near the forest entrance. The earlier one-second stall remains unexplained. No timing exclusions, gameplay changes or speculative hitch workaround were applied.

## Regression and delivery

- The six [filmed returns](Drives.txt) had zero impacts, gravel excursions or restarts. The paired films use one image per three simulation frames at 20 fps, without sound. Each comparison matches all logged driving fields except elapsed wall time. Captures and the two mist passes were separate from benchmarks. The prior PortBack fixtures supply both river crossings in the opposite direction to the original Port route.
- [5,401 legacy gameplay and camera samples](Matched.txt) and [3,093 traffic states](Traffic.txt) matched. [80 traffic checks and native event tests](Legacy.txt) covered both Duels, workshop unlock, repair and stock restore, garage inputs, 20 sky switches and two cycles, scored routes, retry, ghost, best and relaunch. The older screenshot fixtures report filtered statistics for historical comparison only. The table above uses separate unfiltered runs.
- [Handling](Handling.txt) and [ten-car profiles](Fleet.txt) matched Wave 18 byte for byte. Offline checks covered [Brick Terrace](Estate.txt), [highland](Ridge.txt), [quays](Banks.txt), [freight](Freight.txt) and [rivals](Duel.txt). Motor, route geometry, collision code, camera, score, records and ghost formats are unchanged.
- Launch `Builds/Mac/Sideways.app`. [Release checks and hashes](Release.txt) cover Universal Intel + arm64, strict ad hoc signature verification on disk and after extraction, both ZIP CRCs, QA hook scans and actual production startup on M2. Local archives are `Builds/Sideways-macOS.zip` and `Builds/Sideways-Windows-x64.zip`. Windows x64 was cross-built only. No notarization, Intel runtime or Windows playtest. Driving and navigation used scripted native input and virtual controls. The frames were reviewed visually. Human handling, physical controller use and human wayfinding remain untested.
