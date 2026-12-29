# After Hours · First Shift

[Six views](Overview.jpg) · [Full native chapter](Chapter.mp4) · [Club finale](Finale.mp4) · [Input and result log](Chapter.txt) · [How to reproduce](../../Tools/Shift/README.md)

From [Home](Title.jpg), move right to **Career** or click the sunset tab. [Dana offers a slot](Opening.jpg). One confirmation skips to the [mill grid](Grid.jpg). Racing earns the trust of a driver who can get the player into a private crew's next race. The brother's crash remains unresolved.

## What the player actually earns

| Run | Result | Consequence |
| --- | --- | --- |
| [Factory Flow](Factory.jpg) | Stock Vela 240, 3,402 points. Five sectors in 27.96 s. Bronze starts at 1,250. | Fresh classic result, per-car record, splits, ghost and [real side skirts](Skirts.jpg). |
| [Radek at the sidings](Branch.jpg) | [Freight Loop after rain](Freight.jpg), 1,845 points against 550. | [Radek](Radek.jpg) gets the driver onto the summit grid. Even five clean sectors leave the classic aero and clean-driving awards locked. |
| [Iva at the quay](River.jpg) | Equipped Nami S, 3,070 in the factory. After a [Freight timeout](Timeout.jpg), [Two Banks in amber light](Banks.jpg) earned 2,835 against 850. | [Iva](Iva.jpg) is the contact. Returning later for a 2,263-point Freight finish keeps her invitation. |
| [Club Summit](Club.jpg) | [Iva and Radek on the grid](Start.jpg), [blue-hour descent](Bend.jpg), all ten forward gates, 30 s limit and seven seconds after first. | A win needs positive net style. Equal style uses time, then the existing grid tie-break. |

The fresh keyboard run [crossed first with zero style](Zero.jpg) in 16.344 s. Iva won with 653. Retrying in the same Vela earned 768 against 645 and 559. The Nami won with 847 against 648 and 557. Both saves were reopened at each checkpoint. The Nami began with an isolated legacy fixture including existing medals, equipped parts, Pro selected, night rain and a prior Duel best. Old skirts remained usable and an old medal never counted as a chapter finish.

The separate filmed stock run delayed throttle by one third of a second after green. [Radek finished first](Finish.jpg) in 17.639 s. The player crossed second in 17.994 s with 619 style against 557 from each rival. Iva finished in 20.233 s. The timing choice was found with the [existing pass solver](Grid.txt). No field, scoring or motor changes. Both stock and fitted Vela runs earned 1,845 in 5,334 ticks at the depot. The fitted 768-point Club win also matches the stock [offline Club result](Duel.txt).

[Invitation](Invite.jpg) · [Earned pass](Garage.jpg) · [Restored checkpoint](Restored.jpg) · [Iva's invitation](Contact.jpg) · [Different car](Different.jpg) · [Garage from Home](Garage720.jpg) · [Free Drive](Free.jpg)

The filmed profile was reopened and rematched in the Vesper R. Its 757-point win left the original Vela card and its 619-point score intact. The garage uses a cut-paper sunset and a turning road, repeated on the title tab and invitation. The first inspection showed a clipped nose, text reaching into the classification and a pass covering the roof. The final framing pulls back and gives the pass and dialogue dedicated space. The film and the Vesper return use the final layout. Some branch and input stills come from the earlier validation pass, with the same run logic.

## Persistence boundaries

[FirstShift.cs](../../Assets/Drive/FirstShift.cs) binds a ticket to the start, covering presentation, the Club field, the record policy and the accepted route. The save at `svit.afterhours.first.1` contains the first scores, first qualifying contact, checkpoint, original win and stable pass and invitation IDs. A second copy of the same serialized state permits recovery from a malformed or unknown primary value. Both are local PlayerPrefs in the same profile. This does not protect against loss of the whole preferences file.

Only Factory Flow uses classic Mastery storage. The alternate lines use the live bronze thresholds and the same sector judge without loading the classic best. The private Duel uses the same three motors, opponents, timing, contacts, penalties and ranking. The chapter never changes the saved field or Free Drive sky. Private finishes bypass the record books and Workshop awards. A pause restart keeps the ticket. An abandoned run, normal shortcut or Free Drive launch cannot qualify for a new checkpoint.

The harness compared serialized classic records including full pose and split arrays, scores, both fields' results and times, unlocks, Workshop selections, clean awards and relevant preferences across the fleet. It checked the saved snapshot after exit mid-run, DNF, rematch and checkpoint relaunch. Separate fixtures exercise partial gates, an actual missed crossing, ties, only one finisher, zero style, deadlines, duplicate settlement and damaged save data. No player preference files are published.

## Matched performance and limits

Apple M2, Metal, Unity 6000.3.29f1 at 1280 × 800. One capped pair per event, Wave 20 `ad18f2c` then the chapter build. These are native QA players after menu and grid setup, without recording inside the measured intervals. The existing Summit fixture starts timing after its grid photo. These compare ordinary drives on the same roster, settings and inputs. Chapter films run separately and do not measure performance.

| Course | FPS | Median ms | p95 ms | p99 ms | Worst ms |
| --- | --- | --- | --- | --- | --- |
| Two Banks, fitted Runa | 59.975 → 59.960 | 16.666 → 16.672 | 17.607 → 17.648 | 18.204 → 18.124 | 30.692 → 43.983 |
| Classic Sport Summit, Vela | 59.833 → 59.814 | 16.712 → 16.668 | 19.357 → 18.014 | 21.331 → 18.968 | 37.592 → 36.752 |

[Full timing summary](Pacing.txt) · [Control trace](shiftPreLoop-trace.csv.gz) · [Chapter build trace](shiftPostLoop-trace.csv.gz) · [Scripts](../../Tools/Shift/README.md)

All 3,870 Two Banks and 1,316 Summit non-clock driving samples matched. The river course reported 455.29 mean draws in each build and peak sampled total allocation of 226.09 → 226.13 MB. Draw recorders sometimes combine frames. These are neither per-frame allocation counts nor GPU memory. Both runs had 21 collections and no focus loss.

The worst river interval increased. At frame 458 the new player reached input 12.273 s into the instrumented session. About 41.9 ms elapsed from the previous frame end to that input, with unchanged collection count. Its camera callback took about 1.86 ms. The control peaked at frame 465 near 12.432 s. This resembles the [existing time-dependent pause](../Depth/Dwell.txt). The cause is unresolved. The single pairs establish no general speedup or locked 60 FPS. Wave 20's transparent warmup and tyre reuse are unchanged.

## Verification

The [native films](Films.txt) use 1280 × 800 source frames, sampled every third render frame and encoded at 20 fps at simulation speed. They are silent. The 105.75-second run begins at the title screen and continues to the garage without a cut. The 32.5-second extract includes the Summit briefing, race and result. Native keyboard, mouse and virtual gamepad events were scripted. During driving the QA scripts fed steering, throttle, brakes and handbrake at 60 input samples per simulated second. The production integration and judges ran normally. The driver logic is absent from shipping builds. This shows a possible playthrough, without measuring how long a new human player will take.

The local suite supplied [Vela handling](Handling.txt) and [all ten profiles](Fleet.txt) byte-identical to Wave 20. It also checked the [estate](Estate.txt), [highlands](Ridge.txt), [freight route](Freight.txt), [quays](Banks.txt) and [Duel rules](Duel.txt). The chapter demonstrations used a Vela and an equipped Nami, with a Vesper rematch. There is no claim of ten separate full chapter playthroughs. The [first steering pilot](Pilot.txt) missed the Factory finish on four profiles. The [follow-up native solver test](Access.txt) qualified all ten cars on all four events, including Club wins. The Pico needed less steering at the carousel. The Strix and Flint needed less throttle. The Runa banked bronze-level points early but missed a later gate. Steering four metres ahead at an 8 m/s target through the final two sectors gave a five-sector 1,598-point finish without contact. Some other qualifying runs had contact. These are in-memory driving checks on the real valley solver, separate from the complete menu-to-invitation runs.

[Reproduction instructions](../../Tools/Shift/README.md) include all test entry points. The emitted chapter log includes both profiles, live attempts and explicitly constructed edge cases. No AI, weather rules, road surface, tyres, body fits or 180 Hz physics were changed. The [Emric reference](../../REFERENCE-EMRIC-2026-12-29.md) and [future event brief](../../ROADMAP-DESIGN.md) are planning documents only.

[5,401 legacy and camera samples](Matched.txt) and [3,093 traffic states](Traffic.txt) matched the prior references. The legacy comparison excludes visual particle counts and wall time. [Native regression log](Legacy.txt) covers the 80 traffic checks, dry and storm transitions, pause and retry, ghost and equipment relaunch, dent and repair, identical Duel classifications and all six previous event traces.

The separate legacy camera regression records 32 stills. Its first pass overlapped offline work and had an 84.309 ms interval at sample 1,867. [Repeating without those other jobs](Repeat.txt) measured 17.550 ms there and 18.830 ms at worst within 27 frames either side. A 66.58 ms interval occurred elsewhere in the repeat. This capture fixture excludes the first 120 frames and short screenshot windows from timing statistics. It is not the uncaptured matched performance test above. The spikes remain unattributed.

## Delivery

[Release log and SHA-256](Release.txt). Both ZIPs passed CRC tests. The managed assemblies contain the chapter, pass and invitation strings and exclude the known test hooks. The macOS Universal app at `Builds/Mac/Sideways.app` launched through Launch Services and initialized Metal on Apple M2. Local and re-extracted ad hoc signatures passed strict verification. The separate window-inspection session expired, so the launch evidence is the player log. The chapter footage and input tests used the native instrumented player. No human driving evaluation, physical pad, Intel Mac or Windows runtime test was performed. Windows x64 was cross-built. No notarization.

The existing ValleyAir diagnostic still appears on D3D11 and Metal. No corresponding artifact was visible in the reviewed native frames. The shader is unchanged. The full control legends review remains in the Open Roads brief.
