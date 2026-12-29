# Living Valley Traffic · Wave 22

From the works, take **Play → Continuous** and head east on the north quay. The first crossing has a teal lattice, the second is a high stone railway viaduct and the far road bridge has a red arch. Stop beside the viaduct to hear a railcar approach, then follow the river to watch the smaller launch turn just inside the red arch. Try Night rain from the teal bridge to see the tug's running lights.

[Drive under the train](Running.mp4) · [Cross the river beside the launch](Crossing.mp4) · [Daylight turn with audio](Turn.mp4) · [Night rain with audio](Tug.mp4)

![Native gameplay and two inspection views](Contact.jpg)

## A short working railway and a sheltered reach

The [railcar and two boats](../../Assets/Drive/RiverStock.cs) use original procedural meshes and shared valley materials. The railcar has a rounded steel roof, two driving cabs, a low cream window band, saloon lights, split cab windscreens, underfloor machinery, flanged wheelsets and lamps that change ends. The orange tug has a stack and mast. The smaller launch has a teal roof and skylight. Both have a timber foredeck, grab rails, fenders and a life ring. The first bridge review showed the boats too far from the road cameras. Moving the turns closer to the spans, adding the deck fittings and widening the foam made the turns easier to follow.

The [timetable](../../Assets/Drive/Passage.cs) runs only while driving in mode 4, including a stationary car, Continuous and traffic practice. Pause and menus suspend it. It resumes after an event and starts afresh on app launch. It uses no random state, PlayerPrefs keys, colliders, traffic agents or changes to the road network. In scored modes it hides the objects and silences their mix. The [sound](../../Assets/Drive/Sound.cs) combines an engine note, paired wheel beats, an approach pitch shift, propeller tone and filtered wash. Proximity, rain and time of day affect the mix. It uses the game's volume and pause controls. No new external assets or services.

* **Rail.** The straight viaduct in [Waterfront.cs](../../Assets/Drive/Waterfront.cs) has rails at x 364 ± 0.85 m and rail heads at y 8.89 m. The 0.39 m wheels sit on those heads. The wheel tread spans lateral offsets 0.78–0.94 m. The body spans at most 3.00 m between railings 7.08 m apart. The car's center runs 235 m from z −201 to +34, inside a 256 m track. Even the buffers and couplers stay on the span. It accelerates and brakes over seven seconds at each end, reaches 9.4 m/s, waits 29 or 44 seconds and changes cabs. One complete cycle takes 137 seconds. There is no artificial return curve or jump to a new start. The viaduct's existing player cutaway applies to the carriage.
* **Water.** The transverse steel beneath both road bridges starts at y −0.47 m over water at −0.68 m. The 21 cm gap cannot take a cabin. Both vessels turn short of those beams and sail under the stone railway arch in both directions. The loaded hulls extend below the actual surface, with 25 mm heave and small roll and pitch. The tug's mast reaches 2.71 m above its waterline. The arch rises to 6.85 m above road datum at mid-channel. The boats slow from about 4.02 to 1.28 m/s into opposite 3.25 m radius turns. Each lap takes 172 seconds. They start 54 seconds apart. Five tapering ribbons sample 2.44 seconds of earlier stern positions so the foam trails around each bend.
* **Clearance.** The [sweep](Movement.txt) checked 30,960 stations at 180 Hz using a 2.62 × 5.70 m envelope around both boats, including margins. Their centers stayed at least 6.50 m apart. The swept hull ranged from x 222.486 to 530.514 m and z −54.514 to −43.486 m. It stays clear of the quay walls, road bridge girders, viaduct piers and crane hooks. The largest sampled translation was 22.4 mm per step. No road or crossing geometry was altered.
* **Visibility and cost.** Six reused renderers total 5,152 triangles including both wakes. All three transforms continue moving when hidden. The coarse visibility cutoff is 100 m from the player, beyond the normal driving view. Wake geometry updates only nearby. There are no intermediate mesh swaps or new textures. In a separate warmed test, 1,000 calls near the crossing allocated zero managed bytes on the calling thread. This excludes construction, audio, engine internals and unrelated gameplay.

## Native evidence

The [movement log](Movement.txt) and [190-second trace](Rail.csv.gz) follow one stationary Runa at the standard elevated camera. The railcar crossed the same road point at 39.8, 87.9 and 176.8 seconds. The tug passed the viaduct at 50.1 and 129.9 seconds. The launch crossed at 11.9, 104.1 and 183.9 seconds. At 10 Hz the entire trace stayed within speed bounds including both reversals. The native pause check froze the train in motion.

[Outbound](Outbound.mp4) · [Return](Return.mp4) · [Next service](Local.mp4) are separate uncut excerpts of that observation, with the time between them omitted. [Wheel and rail inspection](RailDetail.mp4) and [Tug under the arch](Arch.mp4) use two explicit QA camera positions. The other films use the ordinary gameplay camera. The index sheet's second row contains the two inspection views. The observation fixtures place the car once after normal garage selection. They do not move the train or boats for the shot. [Films and frame ranges](Films.txt) identify the source intervals.

The two driving clips at the top are uninterrupted excerpts of a single 1,286.799 m hub round trip. A scripted driver took the fitted Runa past the viaduct and across both road bridges using regular steering, accelerator and brake inputs. Zero contact, gravel, restarts or event writes. Those two excerpts are silent. All others include the native stereo mix at 48 kHz. Images were sampled every third render frame at 60 Hz simulation and encoded at 20 fps. No film or still capture ran during performance timing.

## Apple M2 · Metal · 1280 × 800

[Three pairs](Pacing.txt) of equipped Runa Continuous runs in Night rain compared Wave 21 `c0ed063` to this revision. Order was control A, candidate A, control B, candidate B, control C, candidate C. The first control preceded the art review and a session break. The other five ran consecutively. Every run matched on all 6,988 logged driving samples excluding wall time. The loop condition advances its counter once more when it detects completion. The native summary consequently prints 6,989. The table pools frame intervals within each build. Warm figures start after the first ten simulated seconds. The full range retains startup and every outlier.

| Window | FPS | Median ms | p95 ms | p99 ms | Worst ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Wave 21 full | 59.926 | 16.676 | 17.742 | 18.785 | 47.944 |
| Wave 22 full | 59.958 | 16.681 | 18.329 | 19.632 | 88.735 |
| Wave 21 warm | 59.935 | 16.676 | 17.700 | 18.693 | 33.675 |
| Wave 22 warm | 59.969 | 16.680 | 18.299 | 19.602 | 88.735 |
| Wave 21 viaduct | 59.968 | 16.697 | 17.905 | 18.916 | 32.945 |
| Wave 22 viaduct | 59.969 | 16.676 | 18.360 | 19.783 | 33.150 |

The warmed p95 cost rose 0.599 ms and p99 rose 0.909 ms. Mean reported draws rose from about 147.26 to 147.76. Peak sampled total allocated memory went from 222.01 to 222.36 MB. The recorder samples memory every 120 frames and can group draws across frames. No run lost focus. Each had 33 or 34 collections. These are whole-player measures. They do not isolate GPU time or prove locked 60 FPS.

[Matched slow frames](Intervals.txt) show one 88.735 ms candidate interval at frame 5,396 beside the lattice bridge. Its pre-input gap was 14.917 ms, input to camera begin was 71.495 ms and camera callbacks spanned 2.270 ms. No collection or focus change was logged. The other candidates measured 16.227 and 16.307 ms there, with 17.977 and 17.849 ms maxima over ±30 frames. Its cause is unresolved. The separate pre-input delay around 12.2–12.4 seconds from instrumentation start persisted in both builds. That earlier delay occurs far from the crossing. Neither finding establishes a return of the Wave 20 first-use tyre hitches. No physics or shader workaround was applied.

## Compatibility

* [5,401 legacy samples](Matched.txt) matched gameplay and camera state. [3,093 traffic states](Traffic.txt) matched across clean, glance and impact fixtures. [Native checks](Legacy.txt) include all 80 traffic checks, dry and storm changes, equipment relaunch, dent and repair, retry and ghost visibility. Summit and Ridge Duel returned identical results. Estate, Kiln, Ridge Rival, Freight, Two Banks and Freight Arches matched all recorded driving fields apart from wall time.
* [First Shift](Chapter.txt) replayed the fresh Vela and equipped Nami paths through both contacts, a failed run, a lost Duel, qualifying wins, rematches and relaunch. Both profiles matched the previous scores, gate counts, classifications and finish ticks. Private replays preserved the legacy save and ghost strings. The harness includes constructed rule and corrupt-save checks in addition to the live chapter drives.
* Offline [handling](Handling.txt) and [all ten profiles](Fleet.txt) matched Wave 21 byte for byte. [Estate](Estate.txt), [highlands](Ridge.txt), [both banks](Banks.txt), [Freight](Freight.txt) and [Duel](Duel.txt) include the previous geometry and rule cases. The offline .NET commands printed CSSM_ModuleLoad diagnostics and exited successfully. The ten-car tests are solver checks. The filmed river drives use a Runa.

[Reproduction instructions](../../Tools/Passage/README.md). Navigation and driving were scripted through the native instrumented player, with keyboard, mouse, virtual gamepad and the usual 180 Hz motor. No human driving evaluation or physical pad test. Ordinary save data was kept separate. The Open Roads control legends, Chain Reaction and One Garage remain future work.

## Delivery

[Build, startup, signature and SHA-256 evidence](Release.txt). After archiving the injected QA files outside Assets, the Windows x64 and macOS Universal production builds both succeeded. Both ZIPs passed CRC and managed assembly checks for the new models, legacy content and absence of known QA entry points. The local and re-extracted Mac apps passed strict ad hoc signature verification. Launch Services opened `Builds/Mac/Sideways.app` and the production log confirms Unity initialization and Metal on Apple M2. The driving and camera captures above come from the separate native QA player. Windows was cross-built only. No Intel Mac runtime test, notarization or Windows playtest.

The URP build reported unsupported ray-tracing shader variants. The previously documented ValleyAir compiler warning did not appear in these two production logs. The shader is unchanged and the diagnostic remains open.
