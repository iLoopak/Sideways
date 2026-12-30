# Chain Reaction · Radio ridge

Wave 23 on Open Roads `ababa92e` • Event 19 • Club and Expert

[Watch the complete Club win with sound](ChainReaction.mp4) · [Expert fork](Split.mp4) · [Stay on the main road](MainRoad.mp4) · [Bell Bend contact and recovery](BellBend.mp4)

In Free Drive, open the world map, filter to Rivals and pick R3. Pin it and stop at the ridge grid, or use Quick start. Drift on fresh road, then use **T / X** or click the live action. Steer through the slow beat. The shortcut is on the driver's right. The original bend stays open. At Bell Bend leave the driver's left clear. These directions are relative to the car in the fixed elevated view.

![Race, contact and results](Contact.jpg)

## From the first pilot to the fork

![Pilot on the left, new presentation on the right](BeforeAfter.jpg)

Left is the discarded disc pilot. Right is the same Club Vela without firing, same native camera, dry daylight, 1280 × 800. The top images come from exact matching input states through sample 713. The second row compares the same approach near the eighth gate. The discarded pilot had already fired there, so those two frames differ slightly in position.

![Open gallery and the two physical roads at matching stations](Fork.jpg)

Two bars release 18 individually animated timber panels. The road is a 72 m station interval from 638 to 566 with grouted shoulders, a planted bank and a vent house on a walled island. The two paths are separate for the central 36 m. The 9.4 m horizontal section follows the new edge curve. The same stations drive the mesh, the nearest-segment boundary solver, the pilot and gate 8. The closed entrance is solid. It releases at tick 87 after activation. Warm-up, thresholds, clean slide and the 180 Hz vehicle step are shared across the field. The alternate lane can earn charge too. A driver already committed to the bend continues around it. Opening the gallery gives rivals a chance to take it.

One bar releases six staggered pieces of stage stone. First contact starts after 207 ticks. Each piece has a separate contact interval and rolls clear within 1.4 seconds of first landing. The closest of the three vehicle discs receives a normal response. One impact per car can take additional speed. A miss still costs charge. There are no civilian cars, career awards, event records or ghost writes. The ordinary ridge meshes and contact shade return on exit.

The two fire windows are 27–6 and 38–5 longitudinal metres before the scenes. Each four metres of fresh controlled slide fills a bar, capped at two. Each scene fires once with 612 ticks of cooldown. The local clock dips to 30% around contact for the player, both rivals, gates, finish window and scenery together. The driver retains steering. The camera impulse peaks below 6.4 cm. Directional warning tone, granular roll, impact and settling tails use the game's original stereo synth. Dust uses the existing tyre pool and debris reuses 38 transforms.

## Driving evidence

- The Club win crosses ten gates in 39.206 s. Radek finishes in 39.950 and Iva in 44.433. During the breach the recorded steering input changes from 0.009 to 0.651 at the bottom of the slowdown. The wheel response ranges from 0.009 to 0.537. The uncut clip starts on the title screen and ends on the result.
- In the Expert split the player and Iva cross gate 8 at x 51.40 and 50.60 m. Radek has already committed to x 71.62 m. Radek wins in 37.056 s. The player finishes second in 39.172. The other main-road clip shows a deliberate choice after spending both bars.
- In the late Expert drop Iva slows to 0.069 m/s and accelerates back to 13.001 m/s. She qualifies at tick 7,881 with 95 ticks left. A longer hold in an early pilot left her outside the seven-second cutoff. Another run catches the player instead. [Rival hit](Hit.jpg) · [Self-hit](Self.jpg) · [Loss](Loss.jpg)
- The original post-finish braking allowed two classified cars to stop in the same space. Arcade finishers now roll clear into staggered stopping positions. Only classified cars interact with each other during this run-out. The offline 40-heat comparison retained the same printed classification, elapsed times, branches, contacts and drift distances.
- [Field traces and checks](Field.txt) · [All ten cars on both roads and negative fixtures](Bench.txt) · [Map entry](Atlas.txt) · [960 × 600](Small.jpg) · [1920 × 1080](Wide.jpg) · [Retry and return](Return.jpg)

## Compatibility

[5,401 legacy samples](Matched.txt) and [3,093 traffic samples](Traffic.txt) match earlier native non-clock states. The [regression log](Legacy.txt) includes 80 traffic checks, unchanged Summit and Ridge Duel results, weather recovery, Workshop, ghost, relaunch and six prior district traces. Both [career branches](Chapter.txt) retain the original classifications and finish ticks. [Vela](Handling.txt) and [fleet handling](Fleet.txt) byte-match the Passage fixtures. [Estate](Estate.txt), [highlands](Ridge.txt) and [banks](Banks.txt) cover separate route suites.

## Frame pacing

Apple M2, Metal, 1280 × 800. Each heat used a separate native process with the same 60 Hz scripted input cadence, recording actual wall-clock intervals without film capture. Warm rows discard the countdown and 600 moving frames. The two sets of matching runs agreed on all recorded driving and opponent states within each set. All four shared the first 1,406 samples before the decision. After that the drivers can travel different roads. [Full pacing and capture conditions](Pacing.txt)

| Warm sequence | FPS | Median ms | p95 | p99 | Worst | Mean draws, full run |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Club main road A | 59.989 | 16.710 | 19.688 | 21.015 | 24.539 | 159.04 |
| Club both triggers B | 59.994 | 16.737 | 20.100 | 21.813 | 24.037 | 164.07 |
| Club both triggers B repeat | 59.987 | 16.692 | 17.899 | 19.293 | 23.927 | 164.07 |
| Club main road A repeat | 59.974 | 16.693 | 18.328 | 20.144 | 24.247 | 158.99 |
| Open Roads baseline, Runa in rain | 59.991 | 16.690 | 18.128 | 18.898 | 21.314 | 187.17 |
| Candidate, same Runa in rain | 59.999 | 16.681 | 19.325 | 20.724 | 23.677 | 187.20 |

The first and repeat breach windows peaked at 21.887 and 18.823 ms. The two rockfall windows peaked at 22.277 and 19.581 ms. The larger 33.016–38.909 ms peaks in all four full runs were near 12.0 s on the probe clock, before the first activation. Most of the interval preceded input, with no focus loss or collection. This is consistent with the earlier startup pause. Its cause is still open. No repeatable first-effect stall appeared here.

The Runa replay follows the same 1,286.799 m with all 6,988 recorded non-clock samples identical to the archived Wave 22b run. The new warm p95 increased by 1.197 ms and p99 by 1.826 ms in this pair. Sampled Unity allocation peaks were 222,800,764 and 222,803,604 bytes. The event logger builds CSV rows in memory. Whole heats recorded 22–23 collections on the main road and 24 with both effects. The release Mono counters did not yield reliable per-frame allocation bytes. These measurements do not establish locked 60 FPS or zero allocation.

The first paused map test logged an isolated 76.681 ms overview interval while focused with no recorded collection. The process exited before saving the inset and plain HUD traces. The cause was not established. Both test orders then completed all four views. With 150 warm frames and 900 intervals per view, overview p95 was 19.072 and 17.764 ms, with maxima of 35.460 and 23.669 ms. Local map maxima were 25.833 and 45.544 ms. Neither order repeated the old sustained slowdown. The partial first run remains in the evidence.

## What was tested

The film and runs use a native Mac QA player. Menus and trigger presses use virtual keyboard, mouse and gamepad devices. A scripted pilot supplies ordinary steering, throttle, brake and handbrake. The atlas survey places the car at each measured start, while the race film uses the real map quick-start flow. Original sound is the same stereo game synth clocked to the captured frames, before the OS mixer. No system audio recording or external sound library. The shorter split, self-hit and display-size fixtures predate the post-finish rollout change. The win, main-road choice, rival hit and timed controls use the final rollout. Earlier legacy checks were retained because the new rollout is exclusive to a classified arcade field.

No manual driver evaluation, physical controller or Windows runtime test. The clearance, anti-farming and invalid gate fixtures are controlled solver checks. Vehicle handling was checked across all ten profiles offline. Native arcade race footage uses the Vela 240. The two scripted reactions are finite authored scenery transitions. Rivals choose their lines and can be hit, but only the player triggers the scenes.

[Reproduction notes](../../Tools/Chain/README.md) · [Release checks and archive hashes](Release.txt)

The Universal app passed strict signature verification in place and after archive extraction. The signature is ad hoc, without notarization. [Shipping title](Shipping.png) is the separately launched production app, showing the existing Regent 30 selection. It initialized Metal on M2 and quit normally. Windows x64 was cross-built. Both archives passed CRC and assembly scans for the event and absence of the private fixtures. Platform ray-tracing shader warnings occurred during the build. The prior ValleyAir warning did not appear in these incremental logs and remains an open historical diagnostic.
