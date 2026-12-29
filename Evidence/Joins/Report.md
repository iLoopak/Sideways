# Wave 18 · Seamless Districts

The left side of every comparison is [Wave 17](https://github.com/iLoopak/Sideways/commit/ab0587c73c19fc8afb9a5bd247ad15319512bcf4). The right side is this revision. Both use the fitted Runa, the original elevated camera and a fixed sky. [Seven lower inspection pairs](Low.jpg) show the ground and curb joins. All images come from the native Unity player.

| Out and back | Dry comparison | Night rain comparison |
|---|---|---|
| Forest → Brick Terrace · 826.979 m | [Stills](Hill1.jpg) · [Drive](Hill1.mp4) | [Stills](Hill5.jpg) · [Drive](Hill5.mp4) |
| Works → quarry → highland descent · 2,308.791 m | [Stills](Ridge1.jpg) · [Drive](Ridge1.mp4) | [Stills](Ridge5.jpg) · [Drive](Ridge5.mp4) |
| East quay → East Arch → rail passage → Lock Bridge · 1,328.233 m | [Stills](Port1.jpg) · [Drive](Port1.mp4) | [Stills](Port5.jpg) · [Drive](Port5.mp4) |
| Works → highland climb → quarry descent · 2,308.942 m | [Stills](RidgeBack1.jpg) · [Drive](RidgeBack1.mp4) | [Stills](RidgeBack5.jpg) · [Drive](RidgeBack5.mp4) |
| East quay → Lock Bridge → rail passage → East Arch · 1,328.163 m | [Stills](PortBack1.jpg) · [Drive](PortBack1.mp4) | [Stills](PortBack5.jpg) · [Drive](PortBack5.mp4) |

The pilot crosses the forest threshold uphill and downhill in one drive. Both longer circuits have separate full reverse drives. [All filmed runs](Drives.txt) returned without impacts, gravel or resets. The stills follow the same route order. The films start once driving begins and run without cuts, at simulation speed, 20 fps without audio. [Frame counts](Films.txt) · [Reproduction](../../Tools/Joins/README.md).

## What changed on the drive

* The old terrain already blended over 16 m above the watershed. The drain stopped at station 220, the two full-width sidewalks arrived together at 244 and the shoulder changed from forest soil to garden turf. The pilot carries the channel into grated inlets, tapers both rail ends, brings the two walks in five metres apart, and beds the orchard in a finer terrain strip. A tiled waiting shelter, garden wall and warm lamp put the first residential cue ahead of the fork. The road surface, centerline and collision rails keep their original coordinates.
* At the reading hall the old asphalt changed in an arc and the turf changed along a straight grid boundary. The fresh road treatment now comes in above the junction. The meadow blends with the crest using a separate irregular transition. The ground contact texture now spans the orchards and ridge instead of wrapping factory shadows through the estate. Low drainage banks run below a stepped limestone wall on the west and a green cutting on the east.
* The quay had a strip of empty lawn behind the bridge abutments and the viaduct pillars. Stone steps, capped lamps, benches and iron rails establish the bridge landings. The factory wall runs down into the bend. The tight railway approach now has a graded shoulder with a planted toe. The original overhead visibility fade remains active.
* The new meshes are built once with the existing batcher. Road, camera, weather, fog, controls, vehicle definitions, economy, records and ghost code are unchanged. No external assets, packages, music or services were added.

## Native performance

Apple M2, Metal, 1280 × 800. Alternate builds in separate launches, one player at a time. Estate values are medians of three runs per build and sky. The other routes have one full pair per sky. Worst is the largest measured interval. The benchmarks exclude film recording. Estate retains the same milestone PNGs on both builds. Ridge and port have no in-drive captures. [Per-run values, focus, collections, render timings](Pacing.txt) and compressed raw traces are included.

| Circuit | FPS before → after | p95 ms | p99 ms | Worst ms |
|---|---:|---:|---:|---:|
| Estate dry | 59.18 → 59.16 | 18.37 → 18.38 | 20.02 → 19.68 | 115.18 → 115.16 |
| Estate rain | 59.11 → 59.11 | 17.90 → 17.96 | 19.12 → 19.02 | 116.18 → 116.58 |
| Ridge dry | 59.97 → 59.98 | 18.42 → 17.87 | 19.69 → 18.55 | 53.45 → 48.05 |
| Ridge rain | 59.98 → 59.97 | 17.79 → 18.49 | 18.39 → 19.73 | 59.08 → 55.87 |
| Port dry | 59.97 → 59.95 | 18.38 → 17.57 | 19.46 → 18.27 | 30.52 → 42.03 |
| Port rain | 59.98 → 59.98 | 18.40 → 18.36 | 19.86 → 19.69 | 46.70 → 31.12 |

Sampled Unity allocation increased about 4.5 MB, from 217.5 to 222.0 MB on estate dry. Mean draws rose from 125.4 to 126.7 there and from 137.2 to 139.6 in port rain. These are sampled totals. Port dry had a higher single worst frame and ridge rain a higher p95. The small sample cannot establish a lasting change or locked 60 FPS.

**Repeatable ridge hitch.** All four ridge tests peaked at frame 7,740 near x 71.027, z 703.816. No focus loss or collection was observed across this interval. In the revised build the dry frame spent 14.316 ms from the last frame end to input, 0.392 ms to camera begin, 33.312 ms between the render pipeline camera callbacks, then 0.027 ms to frame end. In rain these were 12.186, 0.779, 42.868 and 0.038 ms. This localizes most of the delay to the camera render interval. The callbacks measure elapsed wall time and cannot separate renderer CPU work from driver or GPU waits. The draw counter occasionally returns zero. The hitch remains open.

**Intermittent estate pause.** The [prior rainy control](../Banks/Focus.txt) lost one second at frame 2,572, with focus retained and no collection delta. No comparable pause or sustained slowdown occurred here. Pacing.txt includes the worst interval in a 61-frame window around that spot for every estate run. The much shorter whole-run estate peaks coincide with still capture positions. The cause of the one-second pause remains unknown. [Preflight](Preflight.txt) preserves the initial fixture failure when timed disabled the counter coupled to those still triggers. Restoring the established triggers for both builds resolved the assertion without changing gameplay.

## Compatibility and delivery

The 20 benchmark drives matched 4,907 estate, 12,722 highland and 7,313 port samples per run, excluding the clock. All returned without impact, gravel or reset. [5,401 legacy gameplay and camera samples](Matched.txt) and [3,093 traffic states](Traffic.txt) matched. [80 traffic checks and native event tests](Legacy.txt) covered both Duels, workshop and stock, weather, ghost relaunch, scored finishes, retry, keyboard, mouse and virtual gamepad. Two Banks and Freight Arches include seven extra samples before the prior filmed reference begins.

All ten car profiles passed the [estate](Estate.txt), [highland](Ridge.txt), [river](Banks.txt) and [freight](Freight.txt) suites. [Summit](Duel.txt), [handling](Handling.txt) and [fleet](Fleet.txt) checks passed. Handling and fleet outputs were byte-identical to Wave 17. The local .NET build logged macOS CSSM_ModuleLoad warnings. All offline scripts completed successfully.

[Release checks and archive hashes](Release.txt). Universal Mac production startup was checked through Launch Services and Metal. The ad hoc signature verified in place and after extraction. No Developer ID or notarization. Windows x64 was cross-built only. Test driving was scripted on a separately instrumented Mac player. No physical gamepad or human playtest.

The scoped art review used the craft-game-floors art-direction.md and visual-scorecard.md references and the [Unity background execution reference](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application-runInBackground.html). The existing URP palette, camera and light setup were retained. On a five-point visual review of these connectors, palette continuity went from 3 to 4, style continuity from 2 to 4 and lighting depth from 3 to 4. Those are subjective judgments based on the pairs above. Native traces and player logs supplied the liveness checks. No editor-only play session was used.
