# Chain Reaction · The gallery crossing

Wave 23b against [3dac99b](https://github.com/iLoopak/Sideways/commit/3dac99b4d4993ec8b26214f2605ac76bc335df5c) on Radio ridge, event R3. [Original review](Review.md) · [13 s before and after](BeforeAfter.mp4) · [Uncut race with sound](Crossing.mp4) · [Same approach without activation](Hold.mp4) · [Late activation](Late.mp4)

The original fork worked mechanically. It was hard to understand at speed. In the [old film](../Chain/ChainReaction.mp4) the first thing moving is a row of panels along the shoulder. The new view shows water between two raised sections before the button lights. Watch the deck close and the red lamps turn green, then follow the red Vela past the blue roof. The 13-second comparison uses the original view on the left and the revised view and sound on the right. Both runs use exactly the same recorded driver and field trajectory.

![Same car at the same stations, old left and new right](Compare.jpg)

## One transformation

**Two bars** drop the crossing. The fixed camera heading stays put. A gradual pullback frames both banks of the gap on approach, then closes up as the roads rejoin. The first [visual iteration](Revision.jpg) showed why zoom alone was insufficient. The prompt came up before the crossing entered the frame. The revised approach adds forward lead and brings the activation window from 27–6 to 16–6 longitudinal metres before the decision station. This deliberately gives less time to press. The charge preview appears earlier. Each driver stays in control. The original turn remains an option even when the shortcut is open.

The event uses the existing 72 m fork and 36 m island. A 16 m section of asphalt is now absent with the crossing raised. Both ends are closed to vehicle contact. Two moving road meshes follow the real grade and edge samples. At tick 87 the deck joins, the fence clears, the surface becomes driveable and the signal changes. The main road, gates and event IDs stay fixed. Only the closed-course solver sees these changes. Bell Bend remains a one-bar tactical rockfall with an escape lane.

![Approach, travel and landing](Motion.jpg)

The same 180 Hz accumulator drives all three cars, contact, gates and clock. The winning trace has 90 capture steps below full speed, 45 at or below 31%. That is 1.50 s with a 0.75 s trough at a 60 Hz capture cadence. During the trough, steering input ranges from 0.009 to 0.651 and actual steer from 0.009 to 0.537. I kept the 30% minimum. The new framing gives the motion room to read without a longer interruption. The camera impulse decays from a ceiling of 15.3 cm. No camera cut, extra slow-motion setting or global time scaling.

The lowering hoist has its own accelerating teeth, descending tone, damped steel resonance and second latch. A softer spray rises at both shoes. The fall at Bell Bend retains a grainy roll and separate contact sound. The game synth runs in stereo at the capture cadence before the OS mixer. [Audio and video checks](Audio.txt) include true peak measurements. No music, plugins or external samples.

## Decisions and interruption

![Left held closed, right fired. The cars can take either road after it opens.](Decision.jpg)

| Native scripted case | Player | Iva | Radek | Player outcome |
| --- | --- | --- | --- | --- |
| Club, no spend | Main | Main | Main | 39.833 s, first |
| Club, two bars at z 643.862 | Bridge | Bridge | Bridge | 39.206 s, first |
| Club, pointer fire then stay outside | Main | Bridge | Main | 40.833 s, first |
| Expert, Radek committed | Bridge | Bridge | Main | 39.172 s, second |
| Expert, later shot at z 635.968 | Bridge | Main | Main | 41.133 s, second |

The first 1,433 approach samples match for the fired, held and old victory films. At gate 8 the fired player crosses at x 51.625 and the untriggered player at x 71.399. The 0.628 s finish difference includes subsequent racing and the second trigger. It is not a guaranteed shortcut bonus. Every listed run clears all ten ordered gates. [Physical checks](Bench.txt) include both closed stops, the unpaved channel, continuous open clearance, an invalid crossing, anti-farming and both lines with all ten profiles. [Native field log](Field.txt) includes the untouched book, missed activations, [player contact](Self.jpg), [rival hit](Hit.jpg) and recovery.

![Paused mid-fold, seated, restarted and back in Free Drive](Reset.jpg)

At tick 3,852 the pause test held the same camera pose, leaf rotation and field clock for 67 extra capture frames with particles and audio paused. It resumed, retried at age 96 with the deck open, sound ringing and rate 0.30, then crossed the approach again and abandoned at age 70 during descent. Both paths restored rate 1 and cleared effect voices. Retry closed the crossing, raised the deck, emptied the meter and started the countdown. Abandon removed the stage, restored Free Drive and preserved career and records.

## Wall-clock pacing

Apple M2, Metal, 1280 × 800. Separate runs from capture, Club Vela 240, no pixel readback. A–B–B–A order per build. [Raw metrics and peaks](Pacing.txt) use archived original traces and fresh native candidate traces. The old timing script pressed as soon as the car was inside 20 m. The revised window opens at 16 m. Activated runs share 1,406 samples across versions before the first decision. The two untriggered runs match all 2,936 non-clock samples across builds. Warm figures discard countdown and 600 moving frames. Draws are whole-heat means.

| Run | FPS | Median ms | p95 | p99 | Worst warm | Draws |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 23 main | 59.989 | 16.710 | 19.688 | 21.015 | 24.539 | 159.04 |
| 23 both | 59.994 | 16.737 | 20.100 | 21.813 | 24.037 | 164.07 |
| 23 both repeat | 59.987 | 16.692 | 17.899 | 19.293 | 23.927 | 164.07 |
| 23 main repeat | 59.974 | 16.693 | 18.328 | 20.144 | 24.247 | 158.99 |
| 23b main | 59.982 | 16.727 | 18.737 | 20.443 | 26.236 | 150.40 |
| 23b both | 59.991 | 16.707 | 17.786 | 18.406 | 24.147 | 153.17 |
| 23b both repeat | 59.990 | 16.727 | 18.836 | 20.437 | 23.855 | 153.12 |
| 23b main repeat | 59.961 | 16.684 | 17.824 | 18.795 | 24.929 | 150.35 |

The opening windows peaked at 18.758 and 18.801 ms versus 21.887 and 18.823 ms. The full candidate runs still peaked at 25.623–31.572 ms near 12.0 s, before the effect. Each peak preceded input with no focus loss or collection. The cause remains open. Plain-road worst warm time rose in one pair. This Mac does not deliver a guaranteed 60 FPS. Both activated runs saw 24 managed collections including telemetry. Exact per-frame allocation bytes are unavailable in this player.

## Compatibility and delivery

The [5,401-state replay](Matched.txt) and [3,093-state traffic comparison](Traffic.txt) matched the previous native build. [Legacy checks](Legacy.txt) cover all 80 traffic checks, the two classic Duels, six district traces, workshop persistence, weather and ghosts. Both [career branches](Chapter.txt) matched the original scores, classifications, gate counts and finish ticks. No motor, account or profile schema change.

The complete victory film starts from the title via Free Drive, the R3 map marker, Quick start and the Club grid. Virtual keyboard, pointer and gamepad controls exercised the event. Steering is scripted through the existing driver inputs. The separate profiles test is offline. The films use a native Mac QA player, fixed 60 Hz capture and every second rendered frame, with synchronous stereo output from the actual game synth. Film timing is independent of performance measurements. The interruption, pointer, self-contact and committed-rival checks precede a final material correction to the gallery roof. The definitive win, closed crossing and late-shot footage, pacing and regression suite include that correction.

[Reproduction notes](../../Tools/Span/README.md) · [Release verification](Release.txt)

I launched the production Universal Mac app via Launch Services on Apple M2, verified the [title screen with the saved Regent 30](Shipping.png) and quit normally. Both the installed bundle and the copy extracted from the ZIP passed strict signature checks. This is an ad hoc local signature without notarization. Both ZIPs passed integrity and QA script scans. Windows x64 was cross-built only. No human driving session, physical controller or Windows runtime was tested.
