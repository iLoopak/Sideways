# Wave 14 · Hillside Estate

From **Play → Continuous**, head north from the main yard and continue uphill on the forest road. Beyond the former barricade, the house sign leads to the estate. Both halves of the loop return to the same approach. **Play → Brick Terrace** starts the scored version at the lower terrace. Take the right fork, link the gardens, sweep past the reading hall and descend through the chestnuts.

[Uncut yard to estate and back to the pass](brickOut.mp4) · [Uncut customized Runa run](brickFilm.mp4) · [Gameplay views](Street.jpg) · [Route board, results and ghost](Board.jpg)

## Connection and art

The forest road already pointed uphill into the open end of the catchment. Using one two-way approach avoided cutting a second road through the forest or changing the Summit Duel descent. The barricade remains in place for the old scored courses. Free drive and route 13 open it. No civilians enter the new district. There is no separate drive-in event trigger.

[Context](Context.jpg) shows the former end with terrace construction disabled in the native survey, the new approach and the two halves of the district. These are QA orthographic views. [First and revised native views](Review.jpg) show the reading hall moved to the outside of the bend, with a stepped plaza, and the correction of footpaths crossing the west lane. Geometry comes from the original ElmPair, RoseVilla and ReadingHall Blender sources and [generator](../../Tools/Estate/models.py). The terrace reuses the valley materials, tree and mesh builders. The angle of the terrain follows the existing pass, easing from 10.5% to 4.9%. Collision uses cached road-edge segments shared with the curb layout. The assembly and road code builds the static site once, in local batches for frustum culling. No additional quality setting or camera change was needed.

## Driving evidence

- The [native log](Driving.txt) records both directions from the main yard through the same approach and back down the original road to z ≈ 156. The filmed run covered 826.979 m in 4,901 sampled frames, with 32.01° peak absolute slip. The opposite loop covered 827.074 m in 4,896 frames. Both recorded 1.555 m minimum solver clearance, zero impact, gravel or resets. The finish of the free-drive test is on the forest road, short of the starting yard.
- [Ten profiles](Profiles.txt) each passed 4,816 strip probes, 162 arc probes and eight guard impacts, then completed all five sectors in 30.98–31.72 s with scores from 1,669 to 2,933. Medal targets are 700, 1,500 and 2,300 with a 52 s cutoff. The same mastery engine enforces ordered progress, scoring, splits and per-car local ghosts.
- Native Runa 16 with a seeded six-part workshop build scored 2,933 in 31.628 s. Pico 13 scored 2,536 in 31.644 s and Regent 30 scored 1,669 in 31.722 s. All three passed record and retry checks. The Runa relaunch restored the route, selected vehicle, workshop wing, five splits and visible ghost. Its equipment used isolated fixture rewards. The Brick Terrace records came from actual driving.
- [Legacy comparison](Matched.txt) matched 5,401 gameplay and camera samples against Wave 13. [Traffic](Traffic.txt) matched 3,093 states and passed 80 checks after replacing a stale last-row assumption with the position of route 10 in the input fixture. [Summit Duel](Duel.txt) reproduced all three racer lines. The [handling](Handling.txt) and [fleet](Fleet.txt) outputs matched byte for byte. [Freight](Freight.txt) reproduced all ten profiles' route results.
- The [workshop loop](Workshop.txt) passed actual Freight unlock, retry, repair, relaunch and stock restore. The separate virtual input tour remained on Home on its first attempt and passed on a new launch. The repeated Freight performance series missed the post-result retry input in the old warmup, new warmup and new B run. All three finished and saved before that check. The initial paired runs, dedicated Brick Terrace trials and workshop retry passed. The cause of the intermittent input misses remains unconfirmed.

## Frame pacing

1280 × 800 Apple M2, stock Runa, native QA player. One warmup per group. Wall-clock intervals span the timed drive through results. No frame capture during the timed section. [All timings, first controls, warmups and counters](Pacing.txt).

| Course and revision | FPS A / B | Mean ms | p95 ms | p99 ms | Worst ms |
|---|---|---|---|---|---|
| Freight, Wave 13 repeat | 59.60 / 57.87 | 16.78 / 17.28 | 17.69 / 17.56 | 19.27 / 18.73 | 39.66 / 1018.42 |
| Freight, Wave 14 repeat | 59.95 / 59.87 | 16.68 / 16.70 | 18.07 / 18.47 | 18.78 / 19.48 | 33.02 / 33.37 |
| Brick Terrace, Wave 14 | 59.86 / 59.84 | 16.71 / 16.71 | 18.23 / 18.11 | 19.13 / 18.78 | 46.10 / 39.15 |

The first controls under different host conditions ran at 51.77 and 55.52 fps, so the existing district was repeated back to back with the new build. The repeat shows little difference in typical timings and slightly higher new p95. The large old outlier is retained. No claim of a speedup or locked 60. Freight stayed around 210 mean draws. Sampled Unity allocation rose from about 181.4 to 189.8 MB. Brick Terrace averaged 234 draws with roughly 190.1 MB sampled allocation. Estate construction took 39–41 ms during the first measured groups, at scene creation. The cached edges avoid evaluating the curved layout on every disc sample. No isolated speedup was measured for that change.

## Scope of verification

[Reproduction](../../Tools/Estate/README.md) · [Production builds, local signature and SHA-256](Release.txt). Native drives used scripted controls, keyboard, mouse and virtual gamepad. Films use every second simulated frame at 30 fps, downscaled to 960 × 600, without cuts. No human driving evaluation, physical controller or Windows runtime test. Mac signing is ad hoc. The Windows build is x64. No Tripo generation or changes to the ten profiles. Lighting, weather, the next districts and campaign are future work.
