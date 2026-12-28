# SIDEWAYS · Works series

Open Garage, highlight a car and click **Workshop** or press W / controller West. Browse parts vertically and designs horizontally. V / North changes the view. Enter / South fits the preview. Back returns to car selection. Restore Stock clears this car's equipment and retains rewards. The original RS unlock still applies.

[Garage lineup](Lineup.jpg) · [Stock and fitted views](Compare.jpg) · [First unlock](Unlock.jpg) · [Starter choices](Starter.jpg) · [Damage and repair](Panels.jpg) · [Native fleet footage](Fleet.mp4)

The comparison shows Wave 12 stock, fitted front, side, rear and driving camera in each row. The film groups scripted steering, impact and repair shots per car, with camera changes and resets between tests. It uses 30 captured frames per simulated second, scaled to 960 × 600 for distribution. It is not a real-time benchmark.

## What earns each part

| Goal in this car | Reward |
|---|---|
| Available immediately | Ceramic and Lagoon paint, Cutback print |
| Freight Loop bronze, 550 | Rear aero |
| Factory Flow bronze | Side skirts |
| Riverside Rhythm bronze | Hood intake |
| Forest Descent bronze | Alternate wheels |
| Freight Loop silver, 1,300 | Harvest paint |
| New Freight bronze or better without a positive collision impulse | Pace Notes print |

The workshop validates per-car mastery records and split totals, then reads stable part names from a separate preference namespace. Prior records cannot show contact history, so clean eligibility needs a new finish. The finish flag requires an ordered, successful medal run. Parts are cosmetic. Paint and print use renderer property blocks when building a model. Wheel meshes reuse the steering pivots. A preview replaces one exhibit and releases its old mesh. No per-frame material creation or change to the Motor, record or ghost identifiers.

## Native QA on Apple M2

- [Pilot](Pilot.txt) and [final controls](Controls.txt) cover locked preview, timeout rejection, real Freight silver at 1,845, fitting, retry with identical score and record, ghost, impact, repair, relaunch and return to stock. The relaunch read the existing medal. The fresh preference tests included an unknown part ID and an unearned part. No exhaustive corruption fuzzing or import of a human save.
- The scripted keyboard, virtual gamepad and mouse tour fitted starter paint and print, checked another car and reset at 1280 × 800, 960 × 600 and 1280 × 720. [Reproduction](../../Tools/Workshop/README.md). The full fleet art and equipped runs used isolated seeded medals for coverage. Only the Vela wing loop was tested end to end from a fresh save through earning and equipping.
- [Fit and impacts](Fit.txt) cover ten fitted cars and four anchors each. Steering and suspension sweeps had 22.9–28.0 mm clearance against the wheel well envelope. Each impact replaced the original mesh and each repair restored it and cleared power loss. This checks sampled travel and representative combinations. It cannot rule out every small intersection or paint seam.
- [Fascia audit](Fascia.txt) covers revised imported bodies. Nami, Flint and Vesper have local smoothing capped at 14 mm. Some uneven bumper and diffuser shapes remain, especially on Vesper. Mapped paint preserves dark detail and can leave traces of the underlying finish. Vinyl uses fixed door, roof and hood placements. The five imported bases remain AI-generated Tripo H2.5 derivatives with [original provenance](../../Tools/Imports/README.md). No generation or spending.
- Compared to 60daa7b, [5,401 legacy gameplay and camera samples](Matched.txt) and [3,093 traffic states and 80 checks](Traffic.txt) passed. [Handling](Handling.txt) and [fleet tests](Fleet.txt) matched byte for byte. [Freight](Freight.txt) matched apart from build time. All three [Summit Duel](Duel.txt) racer lines matched.

## Frame pacing

1280 × 800 native Runa 16 on Freight Loop. Each timed run covered 1,782 intervals, 351 m and 2,645 points with zero contact, gravel or resets. The runs use fixed simulation time and wall-clock frame intervals. [Individual timings including warmups](Pacing.txt).

| Pair | FPS | Mean ms | p95 ms | p99 ms | Worst ms |
|---|---|---|---|---|---|
| Wave 12 stock | 39.06 / 40.16 | 25.60 / 24.90 | 49.95 / 47.44 | 64.82 / 65.89 | 97.42 / 105.28 |
| Wave 13 stock | 49.66 / 48.70 | 20.14 / 20.53 | 38.23 / 37.62 | 49.41 / 50.32 | 86.81 / 75.09 |
| Wave 13 fitted | 46.44 / 47.63 | 21.53 / 21.00 | 40.10 / 41.48 | 51.57 / 49.53 | 72.76 / 72.98 |

Baseline and current sessions were hours apart under variable machine load. No causal speedup claim. Fitted averaged about 0.93 ms more than current stock, at 210 mean draws and roughly 1.5 MB more sampled Unity allocation with the whole showroom fitted and seeded records. 60 fps is not sustained.

[Production verification and hashes](Release.txt) cover the universal Mac launch via Launch Services, local ad hoc signature and Windows x64 cross-build. Both archives passed integrity and assembly marker checks. No Windows playtest, physical gamepad, notarization or human driving assessment.
