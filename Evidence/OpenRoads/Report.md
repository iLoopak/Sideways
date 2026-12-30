# Open Roads · Wave 22b

Starting point [77a8d72](https://github.com/iLoopak/Sideways/commit/77a8d72a20589f566ba0c040688547292e6aee07). [Previous and current entry](BeforeAfter.jpg) · [Screen contact sheet](Contact.jpg) · [Uncut 44.1 s drive](FromTheWorks.mp4) · [Repeat the tests](../../Tools/OpenRoads/README.md)

## From the loading bay

Free Drive now opens onto the works. Open the map with **M / View**, select a marker and press **Enter / A**. Follow the north-up inset and stop at the start. **E / D-pad up** offers the grid. The start needs confirmation. Where two events share a grid the pin determines which to enter. The map can also open a grid directly. Quick play keeps practice and fast selection available in six-row pages.

The [survey](../../Assets/Drive/RoadChart.cs) samples the existing paving queries at metre resolution, including the two bridge decks, then cuts out static works obstacles. A pin builds one reverse search across that raster. The inset follows the connected cells near the car, so a player can leave a suggested street and pick up directions again. The dots are an approximate street guide. They do not model traffic, swept vehicle clearance or an ideal drift line. Distance is straight-line distance. The red course preview uses the existing lines and road curves where a course exists.

The [entry code](../../Assets/Drive/OpenRoads.cs) uses the shell's event rows, the actual timed and school spawns, first Mastery stations and Duel grids. The same lock checks also guard launch. The Career filter links to First Shift's own briefing and result context. Pinning the location alone selects the classic event. The current session keeps the free car position, heading and sky during an event. Returning stops the car there. Traffic practice starts a fresh incident state with traffic seeded clear of the car. Canceling paused Quick play keeps the actual traffic tick. A fresh process uses the normal hub spawn.

## Native checks

[Input and location log](Navigation.txt) · [Contrast samples](Contrast.txt) · [Film details](Film.txt)

- All three sessions went from home through Free Drive, map, selection, physical approach, stop, confirmation, timed finish, retry, abandon and return. The Vela drove from (−10, −17) to (−0.73, 15.33) near Clipping point, and returned to (−0.72, 15.35). The timed attempt scored 4 points, below the 220 bronze target. The movie runs from launch through the finish and return. It is a silent capture of the native player with scripted steering and virtual inputs.
- Each separate location fixture tested all 18 starts. Sixteen available events entered their exact modes. Summit run and Svit Works Full Run stayed locked on the fresh profile. Only Clipping point was approached from the hub in this specific entry test. The additional route replays and river drive test longer driving separately.
- Tested keyboard, pointer clicks and virtual gamepad, zoom limits, panning, recentering, pause, school, career entry, control editing and cancellation. The map key moved to P and the controller button to X. The old X assignment swapped to View. Both changes worked on relaunch. The editor remaps driving inputs. Menu controls, fallback arrows and analog axes stay fixed.
- The first small and wide captures exposed a displaced route line and missing car heading. Composing the edge transform with the scaled UI canvas and clipping the path in logical coordinates corrected both. The footer uses Barlow SemiBold with 19-unit keycaps and 21-unit actions at 1280 × 800. The measured secondary label, primary label and confirmation cap contrast ratios were 13.49, 16.86 and 6.90 to one across all sizes. These samples cover the stable home controls, not every pixel of every screen.

| Native screen | 960 × 600 | 1280 × 800 | 1920 × 1080 |
|---|---|---|---|
| Home | [View](960/Home.jpg) | [View](1280/Home.jpg) | [View](1920/Home.jpg) |
| Drive | [View](960/Drive.jpg) | [View](1280/Drive.jpg) | [View](1920/Drive.jpg) |
| Map | [View](960/Map.jpg) | [View](1280/Map.jpg) | [View](1920/Map.jpg) |
| Overview | [View](960/Overview.jpg) | [View](1280/Overview.jpg) | [View](1920/Overview.jpg) |
| Locked | [View](960/Locked.jpg) | [View](1280/Locked.jpg) | [View](1920/Locked.jpg) |
| Duel | [View](960/Duel.jpg) | [View](1280/Duel.jpg) | [View](1920/Duel.jpg) |
| Line | [View](960/Line.jpg) | [View](1280/Line.jpg) | [View](1920/Line.jpg) |
| LinesOverview | [View](960/LinesOverview.jpg) | [View](1280/LinesOverview.jpg) | [View](1920/LinesOverview.jpg) |
| Objective | [View](960/Objective.jpg) | [View](1280/Objective.jpg) | [View](1920/Objective.jpg) |
| Approach | [View](960/Approach.jpg) | [View](1280/Approach.jpg) | [View](1920/Approach.jpg) |
| Proximity | [View](960/Proximity.jpg) | [View](1280/Proximity.jpg) | [View](1920/Proximity.jpg) |
| Grid | [View](960/Grid.jpg) | [View](1280/Grid.jpg) | [View](1920/Grid.jpg) |
| Results | [View](960/Results.jpg) | [View](1280/Results.jpg) | [View](1920/Results.jpg) |
| Confirm | [View](960/Confirm.jpg) | [View](1280/Confirm.jpg) | [View](1920/Confirm.jpg) |
| Return | [View](960/Return.jpg) | [View](1280/Return.jpg) | [View](1920/Return.jpg) |
| Traffic | [View](960/Traffic.jpg) | [View](1280/Traffic.jpg) | [View](1920/Traffic.jpg) |
| Pause | [View](960/Pause.jpg) | [View](1280/Pause.jpg) | [View](1920/Pause.jpg) |
| School | [View](960/School.jpg) | [View](1280/School.jpg) | [View](1920/School.jpg) |
| Career | [View](960/Career.jpg) | [View](1280/Career.jpg) | [View](1920/Career.jpg) |
| Quick | [View](960/Quick.jpg) | [View](1280/Quick.jpg) | [View](1920/Quick.jpg) |
| Garage | [View](960/Garage.jpg) | [View](1280/Garage.jpg) | [View](1920/Garage.jpg) |
| Workshop | [View](960/Workshop.jpg) | [View](1280/Workshop.jpg) | [View](1920/Workshop.jpg) |
| Records | [View](960/Records.jpg) | [View](1280/Records.jpg) | [View](1920/Records.jpg) |
| Settings | [View](960/Settings.jpg) | [View](1280/Settings.jpg) | [View](1920/Settings.jpg) |
| Bindings | [View](960/Bindings.jpg) | [View](1280/Bindings.jpg) | [View](1920/Bindings.jpg) |
| Listening | [View](960/Listening.jpg) | [View](1280/Listening.jpg) | [View](1920/Listening.jpg) |
| Bound | [View](960/Bound.jpg) | [View](1280/Bound.jpg) | [View](1920/Bound.jpg) |

## Continuity with Wave 22

- [5,401 legacy samples](Matched.txt) matched all compared non-timing driving and camera fields over 16,200 physics ticks. [3,093 traffic samples](Traffic.txt) and all 80 native traffic checks passed. The screenshot replay has readback overhead. Its 64.14 ms peak outside the comparator's image exclusions remains unattributed. Use the no-capture traces below for frame pacing.
- [Native route, weather and Workshop log](Legacy.txt). Both Duel classifications and all compared state fields in Brick Terrace, Kiln Road, Ridge Duel, Freight Loop, Two Banks and Freight Arches matched the prior runs. Rain resumed after a dry event, two full sky cycles and 20 switches passed, and the equipped Runa's record, splits and ghost survived relaunch. The motor, scoring judges, ambient timetable and save formats are unchanged.
- [First Shift](Chapter.txt) replayed both the new Vela and an equipped Nami profile. Factory credit, Radek and Iva branches, loss, wins, invitation, rematch and return passed. Line scores, gates, finish ticks and classifications matched the original chapter. Private events left classic records and ghost contents intact.
- Offline [Vela handling](Handling.txt) and [ten-car profiles](Fleet.txt) matched Wave 22 byte for byte. Additional benches covered [Duel](Duel.txt), [Freight](Freight.txt), [Estate](Estate.txt), [Ridge](Ridge.txt) and [both banks](Banks.txt).

The compatibility suite ran on the first working map build. Subsequent changes included the street guide, shared-location selection, pause and binding refinements, and scaled line rendering. The final QA player ran the three-size tours, location tests, relaunch, both complete career paths, film and paired driving checks. The earlier telemetry suites were retained rather than repeated after the presentation fixes.

## Frame pacing on Apple M2

[Measurements and peak breakdowns](Pacing.txt) · [Analysis script](../../Tools/OpenRoads/time.py)

Windowed 1280 × 800 Metal with threaded rendering. No captures during timing. The equipped Runa drove the same 1,286.799 m in night rain in all four sessions. Each produced 6,988 identical non-clock samples, including the active Two Banks pin. No impact, gravel, restart, focus loss or event write. The initial control preceded the fresh sequential control, candidate and guided candidate. The first 600 samples are warmup. Timing columns are milliseconds. Draws are means across the full drive.

| Run | Warm FPS | Median | p95 | p99 | Warm max | Full max | Draws |
|---|---:|---:|---:|---:|---:|---:|---:|
| Wave 22 initial | 59.990 | 16.700 | 18.418 | 19.680 | 24.680 | 37.164 | 147.77 |
| Wave 22 fresh | 59.996 | 16.668 | 17.855 | 18.371 | 22.033 | 28.867 | 147.77 |
| Open Roads | 60.001 | 16.665 | 17.746 | 18.290 | 20.611 | 39.290 | 152.56 |
| Open Roads with pin | 59.991 | 16.690 | 18.128 | 18.898 | 21.314 | 32.231 | 187.17 |

The pin costs about 35 additional draws over the unpinned HUD. Against the fresh Wave 22 run, the guided p95 changed by +0.273 ms and p99 by +0.527 ms. Peak Unity allocated memory sampled every 120 frames was 222.33 MB on that control, 222.23 MB unpinned and 222.80 MB pinned. The four moving traces saw 34, 34, 28 and 24 collections respectively.

The full-run peaks all occurred around 12.0–12.4 s, with 28.20–38.32 ms elapsed before input and no collection at the peak. The cause remains open. This timing pattern is separate from the previously corrected first-use skid hitches. The earlier isolated Wave 22 interval of 88.735 ms did not repeat in these drives. One run per new configuration cannot establish a frame-rate guarantee.

### The map held open

The first stationary test exposed a sustained slowdown on the second view. With the Vela at the works, the test held the local map, the full overview, the waypoint inset and the plain driving HUD for 150 warmup frames and 900 measured intervals each. The overview fell to 23.86 FPS with 521 intervals over 25 ms. A second run reproduced it less severely at 50.87 FPS. The third test reversed the map views and added memory probes. The overview now ran at 59.88 FPS while the local map fell to 28.51 FPS. All three slow periods began about 26 seconds after startup, with focus throughout.

[MacActivity](../../Assets/Drive/MacActivity.cs) previously released its existing interactive timing request whenever the simulation paused. The map now keeps that request during focused navigation. The simulation remains frozen. Losing focus or going to an ordinary paused screen still releases it, and system idle sleep stays allowed. The following comparison keeps the slow originals alongside the changed player. Clock behavior on this host does not establish a specific OS scheduling cause.

| Mac timing | Test order | View | FPS | Median | p95 | p99 | Max | Over 25 ms |
|---|---|---|---:|---:|---:|---:|---:|---:|
| Original | Local first | Local map | 59.931 | 16.673 | 18.023 | 18.509 | 40.222 | 1 |
| Original | Local first | Overview | 23.856 | 42.051 | 83.857 | 85.000 | 93.607 | 521 |
| Original | Local first repeat | Local map | 59.963 | 16.714 | 18.113 | 19.335 | 27.005 | 1 |
| Original | Local first repeat | Overview | 50.874 | 16.771 | 48.773 | 79.025 | 84.780 | 70 |
| Original | Overview first | Overview | 59.877 | 16.674 | 17.987 | 18.582 | 38.856 | 1 |
| Original | Overview first | Local map | 28.512 | 33.254 | 74.755 | 77.947 | 87.046 | 601 |
| Updated | Local first | Local map | 59.936 | 16.706 | 17.748 | 18.432 | 34.896 | 1 |
| Updated | Local first | Overview | 59.998 | 16.681 | 17.850 | 18.538 | 29.188 | 1 |
| Updated | Local first | Inset | 60.012 | 16.662 | 17.804 | 18.402 | 21.331 | 0 |
| Updated | Local first | Driving HUD | 60.001 | 16.645 | 17.720 | 18.327 | 20.168 | 0 |
| Updated | Overview first | Overview | 59.932 | 16.679 | 18.057 | 18.686 | 31.938 | 1 |
| Updated | Overview first | Local map | 59.971 | 16.682 | 18.062 | 18.774 | 26.144 | 1 |
| Updated | Overview first | Inset | 60.000 | 16.702 | 18.311 | 19.186 | 19.850 | 0 |
| Updated | Overview first | Driving HUD | 59.994 | 16.678 | 17.973 | 18.326 | 19.036 | 0 |

With the updated timing request, both test orders saw only one interval over 25 ms per map view. The driven replays above were recorded before this focused-map-only change. The [final 1280 × 800 tour](FinalTour.txt) after the change matched the original 102 input and location checks line for line, including the stop, finish, retry, abandon, remaps and all grids.

The local and overview panels averaged about 227 and 282 draw calls, compared with about 146 for the inset and 115 for the ordinary stationary HUD. The Mac Mono thread allocation counter returned only zeros. The frame allocation recorder was unavailable. The additional probes show live Mono memory within 12.65–14.29 MB across the updated views. Map views recorded 10–12 collections per 900 intervals compared with four in the driving HUD. Those whole-player readings include the harness and immediate-mode UI. They cannot establish bytes allocated per frame or zero allocation. The road texture is built once, the search reuses its buffers and marker arrays stay bounded.

## Verification limits

The virtual keyboard, mouse and gamepad tests ran inside a native Mac QA player with dedicated test preferences. They do not measure human usability or a hardware controller. Captures used the same menu and gameplay code as the release, before the focused-map timing change. The timing tests used a windowed M2 session with the display kept awake. The player reported focus throughout, including while the desktop was locked. A production launch is a separate check. Windows is a cross-build only.

[Production launch](Shipping.png) · [Release checks and SHA-256](Release.txt)

The Universal app opened through macOS Launch Services on Apple M2 with the saved Regent 30 selected. The shipping title rendered at 1280 × 800 and the app quit normally. Both the local and extracted app passed deep strict codesign verification with an ad hoc signature. No Developer ID notarization or Intel runtime test was performed. Both ZIPs passed integrity checks and the managed assembly scan for release features and private QA hooks. No new ValleyAir diagnostic appeared in these build logs. The earlier warning remains open. The Windows build logged unsupported ray-tracing shader compilation warnings for Unity packages. There was no Windows visual test.

Local outputs are `Builds/Mac/Sideways.app`, `Builds/Sideways-macOS.zip` and `Builds/Sideways-Windows-x64.zip`. Rebuild them with the commands in the project README.
