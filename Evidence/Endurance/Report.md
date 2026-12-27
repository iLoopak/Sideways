# Sideways / Traffic endurance

[Compare the impact frames and browse the 30-minute drive](Performance.html) · [Raw traces](Telemetry.zip) · [Reproduce the drive](../../Tools/Endurance/README.md)

## Contact frame times

Native Unity Metal player on Apple M2, 1280 × 800. Each result uses three runs on the original c3e73ca build and three on the updated code. Lower is better.

| Contact | Original median | Updated median | Reduction | Worst updated frame from hit through +12 |
|---|---:|---:|---:|---:|
| Right scrape | 66.12 ms | 24.41 ms | 63% | 27.06 ms |
| Frontal impact | 42.82 ms | 16.49 ms | 61% | 17.67 ms |

All six runs matched over 3,093 frames each for every logged gameplay field, including the lead vehicle, score and damage. The right scrape still cost 29 points at full power. The frontal hit cost 337 points with 74% power left. [Full pacing distributions](Timing.txt) include the clean runs, which still had isolated frames around 50 ms.

The old contact path subdivided panels and rebuilt mesh channels synchronously. A first attempt moved the subdivision to a worker but still saw a 33.45 ms frame three frames later. The final implementation also prepares the vertex layout at traffic entry, uses coarser tessellation for scrapes and sends the interleaved vertices in one upload. Physics and scoring change on contact. The visible mesh follows when ready. Repair discards the old work without waiting for it.

## One continuous drive

The real-time Mac player ran for **1,801.16 seconds** across **107,885 consecutive frames**. The Vela 240 completed 15 circuits and travelled 13.855 km through the yards, riverside and forest. All 324,001 physics steps matched the traffic counter. No restarts, repairs or position changes by the test driver occurred. It used the normal driving inputs at 60 Hz. A separate earlier attempt was stopped after the driver repeatedly triggered a low-speed drift on a bend. The corrected driver gates drift entry on speed and heading. The preflight and interrupted attempt are excluded.

Seven civilians stayed active. The closest same-lane center spacing was 9.48 m. The car spent 764.6 seconds within 10 m of traffic. Twenty civilian contacts occurred. Power stayed at the 68% floor after the second hit and the longest interval below 0.5 m/s was 1.2 seconds. This was an automated stress test. Its contact count does not measure typical player difficulty.

The drive averaged **59.90 fps** including startup and screenshots. Frame time reached 18.26 ms at p95 and 19.42 ms at p99. The first cold frontal contact took 32.58 ms and the other 19 were under 18 ms. The 16.67 ms budget can still be exceeded. The first startup interval took 755 ms. A separate 516 ms stall at 26:32 had no associated contact or still capture. Its cause is unresolved. [All drive statistics and contacts](Drive.txt)

## Traffic and compatibility

Civilians sample the lane through turns for obstacles, including the front or rear of an angled player car. They hold brake lights for 350 ms after slowing. They remain on authored tracks. The same straight approach is preserved for the seeded Riverside trial. The native harness passed 80 assertions per repeat including stopping on a forest bend, moving off after clearance, deterministic traffic, all five body meshes, repairs and legacy save fixtures. [Checks](Checks.txt)

[Traffic-disabled comparison](Matched.txt) against c3e73ca reproduced all 5,401 gameplay and camera samples. The original run averaged 60.0 fps and the updated run 59.9 fps. The 95th percentile changed from 17.47 to 17.49 ms. Both Vela tunes reproduced the prior [handling output](Handling.txt) byte for byte.

## Release verification

The 30-minute test used an instrumented native Unity player with the gameplay camera, normal elapsed time and a scripted driver. The release was built separately without that driver. The universal macOS app passed signature verification and launched on Apple M2 with Metal without logged startup exceptions. Both production assemblies contain the new traffic code and exclude the test helpers. Both distribution archives passed integrity checks. Windows x64 was cross-built only.
