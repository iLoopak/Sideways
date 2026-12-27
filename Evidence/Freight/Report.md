# Beyond Svit Works · West sidings

[Uncut native route](Loop.mp4) · [Before and after](Connection.jpg) · [Gameplay](Drive.jpg) · [Test instructions](../../Tools/Freight/README.md)

Choose **Play → Freight Loop** or drive west from the central yard in Free Drive or Continuous. Follow the three yellow chevrons across the north siding. The road swings around the brick water tower and rejoins the apron through the southern crossing. Both gates also work in reverse during exploration. Existing scored events retain their original perimeter behind striped barriers.

## Site and iteration

The two sidings meet level ground at x = −81 m. The existing elevated pass and the southern river made the clear strip behind this apron a natural extension. The new road runs 333.33 m between the gates, with a 14 m cross section, two alternating sweeps and an 18 m radius turnaround. The same sampled edges define the mesh, tire surface and three-disc contact boundaries. Rails sit flush at both crossings. The yard has loading workshops, cast pads, ribbed cargo boxes, drainage slots, signals, an embankment and a stationary shunter. The two original modeled landmarks are editable in [Vodarna.blend](../../Tools/Vodarna.blend) and [WorksDiesel.blend](../../Tools/WorksDiesel.blend).

[First pass](Screens/railStudy-Yard.jpg) · [Revised yard](Screens/railAfter-Yard.jpg) · [Water tower](Screens/railAfter-Tower.jpg) · [Freight train](Screens/railAfter-River.jpg) · [Level crossing](Screens/railAfter-Crossing.jpg)

The first inspection exposed a reversed sidewalk face, two workshop corners crowding the verge and sparse grass around the docks. The second pass corrected the faces and setbacks, added the working surfaces, pallet stacks, stops and rail-side details, and extended the water and railway beyond the bend. The final menu preview looks across the return road to keep the tower out of the foreground. In Connection.jpg the left column is 09f70cb and the right column is the extension. These are native inspection cameras with HUD and distance haze disabled. The drive, menu and film use normal rendering.

## Driving

The Vela 240 ran from the original hub at (−10, −17) through the north crossing, around the entire loop and back through the south crossing to (−9.62, −14.74). It traveled **505.693 m** over 8,544 physics steps at 180 Hz, or 2,848 simulation frames including launch. The frame file covers 2,847 samples after the start input. Minimum reported clearance was 2.728 m. No restart, repositioning, impact or gravel step occurred during the drive.

[Outbound](Screens/railLoop-Crossing.jpg) · [Inbound](Screens/railLoop-Return.jpg) · [Hub](Screens/railLoop-Hub.jpg) · [Frame data](Telemetry.zip)

Freight Loop uses mastery ID 12 and the existing per-car record, split and ghost format. The 48-second limit and 550 / 1,300 / 2,100 medal thresholds apply to all five cars. The scripted Vela earned silver at 29.633 s with clean splits of 353, 360, 428, 362 and 342. Retry cleared the score. Relaunch restored the route, ghost and splits alongside a seeded original event score. The Full Run unlock still depends on the original three lines only.

| Vehicle | Seconds | Score | Minimum clearance |
| --- | ---: | ---: | ---: |
| Vela 240 | 29.633 | 1,845 | 5.20 m |
| Pico 13 | 29.761 | 2,283 | 5.37 m |
| Regent 30 | 29.761 | 1,078 | 5.17 m |
| Strix GT | 29.133 | 1,972 | 5.05 m |
| Vela RS | 29.372 | 1,876 | 5.15 m |

[Bench](Bench.txt) · [Native checks](Checks.txt) · [Saved ghost](Screens/railSaved-Ghost.jpg)

The same steering policy drove every profile through the actual native scene solver. Only the Vela run was filmed. The Regent recovered late in three sectors. All five finished without impacts or gravel. The separate bench checks 17,680 pavement points, 3,564 crossing positions per car in both directions and four deliberate guard contacts per car. It caught an edge precision issue at strip 331. The shared-edge test now allows 0.0001 square metres of signed-area roundoff.

## Frame pacing and compatibility

Apple M2, Metal, 1280 × 800. Times in milliseconds.

| Native run | FPS | Mean | p95 | p99 | Worst |
| --- | ---: | ---: | ---: | ---: | ---: |
| 09f70cb legacy replay | 59.9 | 16.69 | 17.72 | 18.08 | 33.42 |
| West sidings legacy replay | 59.8 | 16.71 | 17.97 | 18.69 | 49.90 |
| Freight Loop | 59.8 | 16.72 | 18.45 | 19.67 | 41.39 |

[Matched replay](Matched.txt) · [Route pacing](Pacing.txt) · [Traffic](Traffic.txt) · [80 checks](TrafficChecks.txt) · [Duel](Duel.txt) · [Handling](Handling.txt)

The established replay comparator excludes warmup and screenshot windows. It matched all 5,401 gameplay and camera states, including the final 690.7142 score. The two longest retained intervals were near the original hub at frames 141 and 143. The cause is unconfirmed. Freight timing used all 1,775 logged intervals from just after the start button through the result, without mid-drive capture. The longest interval was near x = −187 m in the linked bends. The only change after this timing pass moved the menu preview car. These are single runs with occasional missed frames.

All 3,093 traffic states matched across clean, glancing and heavy runs. The 80 native checks passed. Summit Duel repeated the 764 / 673 / 699 result, times and driver metrics exactly. Both Vela handling traces matched Wave 10 byte for byte.

## Release and limits

[Build verification and hashes](Release.txt). Virtual keyboard, mouse and gamepad events navigated the native shell. A scripted driver supplied controls for the runs. No human driving evaluation or physical pad test was performed. The silent 37.6 s movie uses every second rendered frame from a continuous fixed-rate session, encoded at 30 fps. Encoding and capture performance are excluded from the separate pacing test. Windows x64 was cross-built without Windows runtime testing. The Mac Universal build was launched on Apple silicon and signed ad hoc. Intel execution, notarization and distribution through Gatekeeper were not tested.
