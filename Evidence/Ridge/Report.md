# Beyond the Valley · Wave 16

From [Living Valley 67e19ee](https://github.com/iLoopak/Sideways/commit/67e19eeecabe34ed61c54861c0b0e0f8f3a91784) and [Hillside Estate ea94008](https://github.com/iLoopak/Sideways/commit/ea94008298ca9f60acbe21bd0b201c3724b286df). [Reproduction](../../Tools/Ridge/README.md) · [Release and archive hashes](Release.txt).

## Drive the district

[Uncut hub circuit](ridgeCircuit.mp4) · [Kiln Road](quarryFinal.mp4) · [Ridge Duel](divideFinal.mp4). Scripted native Mac runs at normal simulation speed, encoded from alternate frames at 30 fps, 960 × 600, silent. Capture overhead is separate from the benchmark.

The former residential crescent opens on both sides of the reading hall. West leads to the conveyor and kilns. East leads to the forest switchbacks. The two roads meet at the radio relay about 26 m higher. In Continuous, follow either road through the saddle and descend the other back to the factory. Regular Free Drive offers E / D-pad up near the lower west start or ridge grid. It opens the board without forcing a race. In scored Brick Terrace, temporary fences retain the former outside rail.

- [Plan](Plan.jpg) · [Landmarks](Landmarks.jpg) · [dry and night rain](Weather.jpg) · [reverse and local entry](Reverse.jpg).
- [Art review](Review.jpg) shows the first draft on the left and the final pass on the right, with an intermediate silo comparison on the bottom row. The original ground contact mask repeated far beyond its coverage. A clamped 512 × 1200 R8 sheet adds 600 KiB of texels above the hall. The new road uses fine aggregate and restrained seams, with debris confined to verges. The pass also corrected a misconnected silo roof, added a covered transfer belt, softened the approach and added planted banks. Editable geometry is authored in [Highlands.cs](../../Assets/Drive/Highlands.cs) using the existing mesh batcher. No third-party assets or generation.
- [Road model](../../Assets/Drive/Ridge.cs) uses the existing 4.9% northward grade, two openings in the sampled crescent, metre-spaced rails, a 50 m crest radius and a 160-segment cap. Road cross sections expand on the diagonal. Widths below are nominal normal widths, with the collision tests using actual chords. The narrowest section is straight. Its width is twice the maximum of half-width plus disc reach times sin(10°), plus 0.60 m margin per side.

| Road | Width profile | Minimum sampled center radius |
|---|---|---:|
| West | 12 m approach, 26 m apron, 3.682 m scales for 24 m, 7.3 m upper service road, 16 m sweeper | 16.37 m |
| East | 12 m approach, 15.2 m lower passing section, 8.8 m rock cut, 14.5 m upper passing section | 12.21 m |

[All ten profiles](Profiles.txt) completed the loop both ways and both mastery lines with zero impact and gravel. The smallest measured disc clearance was 0.257 m for the Flint returning through the scales, 0.337 m on Kiln Road. Each car also passed 5,484 centered probes at three approach angles in both directions and 360 barrier contacts. In 30 simulated fields all 90 cars completed ten gates. Contact penalties still occur. The one-car section belongs to the west route only.

## Events and persistence

[Native log](Runs.txt). The fitted Runa drove 2,308.791 m in 38,172 ticks from the hub around the west-first loop, then 2,308.942 m in 38,175 ticks on the reverse night route in a separate session. Both ended within 2.2 m of spawn with no restart, contact, gravel, teleport or free-drive record. The Pico opened the local board on the terrace. The ridge entry uses the same handler. Keyboard, mouse and virtual gamepad exercised through the shell.

| Event | Native result | Persistence |
|---|---|---|
| [Kiln Road](Kiln.jpg) · 14 | Fitted Runa 16, 601.04 m, 50.694 s, 3,526 gold | Five splits and visible ghost restored, workshop kit retained |
| [Pine Divide](Divide.jpg) · 15 | Regent 30, 489.74 m, 38.111 s, 2,540 silver | Five splits and visible ghost restored |
| [Ridge Duel](Race.jpg) · 16 | Sport field. Radek 1,177 in 38.661 s, player 1,169 in 40.150 s, Iva 1,074 in 43.767 s | Retry, settings, pause, DNF preserving the best, relaunch and abandon passed |

Kiln Road starts on the west terrace and crosses into the quarry. Pine Divide follows the east switchbacks downhill. Both use five ordered sectors, the existing scoring algorithm and 72 s timeout. Scripted completion scores ranged from 2,535–3,526 west and 2,540–3,358 east. The gold thresholds of 2,900 and 3,000 reward cleaner links. Ridge Duel uses the same Motor, contact, judging and tiebreak rules as Summit with a 60 s cap and seven-second finish window. The scripted player used the Pro pilot. Regular races take actual player input.

IDs 14 and 15 use svit.lines.v1 with route and car. ID 16 uses svit.duel.ridge.1 with car and field, separate from Summit. The bench verified 140 distinct old and new mastery/duel keys, rejected stalled runs and skipped starts. The original ten-car Summit test still expected only 30 rival finishes per field. It now calculates the count from the roster and requires 60/60 for each field.

[Regression log](Legacy.txt) · [5,401 legacy samples](Matched.txt) · [3,093 traffic states and 80 checks](Traffic.txt) · [Summit](Summit.txt) · [Estate](Estate.txt) · [Freight](Freight.txt) · [Vela](Handling.txt) · [fleet](Fleet.txt). Vela and fleet outputs were byte-identical to Wave 15. All 1,896 Brick Terrace samples matched except wall time. The Summit racers' results matched. Workshop, repair, sky handoff, retry and ghost tests passed. Mastery and race relaunch tests used the second art build. The final art build reproduced every recorded Kiln Road and Ridge Duel gameplay sample from that build.

## Pacing and limitations

Apple M2, Metal, 1280 × 800 windowed, high, fitted Runa, one player at a time. Statistics are medians of three runs with the maximum observed worst frame. Mean and percentiles are wall-clock milliseconds. The two workloads have different capture rules.

| Route / build | FPS | Mean | Median | p95 | p99 | Worst |
|---|---:|---:|---:|---:|---:|---:|
| Estate Wave 15 dry | 59.19 | 16.895 | 16.675 | 17.867 | 18.741 | 115.476 |
| Estate Wave 16 dry | 59.23 | 16.884 | 16.672 | 18.270 | 19.154 | 112.387 |
| Estate Wave 16 night rain | 59.24 | 16.881 | 16.676 | 17.965 | 18.966 | 107.433 |
| Full loop dry | 59.93 | 16.686 | 16.672 | 17.998 | 18.882 | 1,008.010 |
| Full loop night rain | 59.96 | 16.677 | 16.675 | 18.179 | 18.929 | 62.237 |

[Estate control](Pacing.txt) used one warmup each and three alternating rounds, with the same scripted stills and 4,907 matching state samples. Worst intervals coincided with readbacks. Outside capture windows the dry worst went from 51.75 to 50.39 ms. Mean draws went from 125.6 to 125.2. Peak sampled Unity allocation rose from 187.18 to 199.44 MB. This includes the larger resident world. It does not measure VRAM or per-frame GC bytes.

[Full loop](District.txt) used three alternating day/rain pairs without in-drive images. All 12,722 telemetry rows matched except wall time. Mean draws were 114.8 dry and 116.6 rain. **Dry C averaged 31.31 FPS with 75.01 ms p95.** A 1,008 ms gap occurred near the estate fork, and the second half sustained roughly 43–49 ms intervals. No focus trace existed in that run. The cause is unknown. The other five runs averaged 59.93–59.98 FPS.

[Diagnostic replays](Trace.txt) measured focus and collection counts. A separate forward hitch near x 71, z 704 repeated with frame CSV output deferred, full focus and no collection at that frame (52.45 ms). Reverse peaked at 37.09 ms. The logged repeat lost focus on 7,334 frames and averaged 58.27 FPS. This does not establish why Dry C slowed down or isolate a GPU cause. These outliers remain open. No locked 60 FPS claim.

All playtests were automated on macOS. No human driving assessment, physical pad or Windows runtime verification. The Mac app is ad-hoc signed. The new geometry retains the valley's stylized grade, cutaway camera and existing lighting approximations. The dedicated connector, surface and effects passes remain future work.

## Event roster available for later planning

| Driving skill | Existing venues | Added variety |
|---|---|---|
| Initial control | Drift School, Orbit, Switchback, Clipping Point | Keep these as short introductions |
| Line and recovery | Factory Flow, Riverside Rhythm, Freight Loop, Brick Terrace | Kiln Road adds the cross-district ascent and precision scales |
| Descent | Summit Run, Forest Descent | Pine Divide adds a longer technical descent |
| Opposition | Summit Duel, Riverside Traffic | Ridge Duel adds a longer physical field with a finish window |
| Endurance | Svit Works Full Run | Keep the 15-sector format distinct from short trials |

Pine Divide and Ridge Duel share geography. Separate them with other venues when sequencing events. No campaign, new vehicles, new economy or river expansion is included.
