# SIDEWAYS — Product backlog

Owner ideas collected on 26 December 2026. These are future development priorities, not changes requested for the currently running Perfect Line/mastery wave. Finish and verify that wave before selecting the next one.

## Next development directions

### 1. Distinct vehicles and data-driven handling
- Expand beyond the Vela 240 and RS tunes with genuinely different cars and original silhouettes: e.g. lightweight coupe, heavier sedan, classic compact, and more powerful sports car.
- Make vehicle definitions data-driven (e.g. ScriptableObjects or the existing equivalent). Parameterize mass, wheelbase, weight distribution, engine torque/power curve, steering lock and response, grip, brake/handbrake strength, gearing and suspension response.
- Give cars meaningfully different drift initiation, stability, transition speed, recovery, acceleration and braking characteristics. Avoid cosmetic-only variants or a single universally superior car.
- Preserve the existing Vela baseline; expose a clear garage comparison and allow future balancing without rewriting Motor.

### 2. Open-road traffic, collision penalties and vehicle damage
- Add believable civilian traffic to suitable open-road sections: directional lanes, predictable speed and junction behavior, with opportunities to overtake safely. Keep closed-course practice and competitions free of civilian traffic unless the mode explicitly requires it.
- Expand existing contact/chain penalties into a fair, understandable collision system. Score/time penalties should reflect severity and player responsibility; minor brushes and major impacts should not be equivalent.
- Develop persistent-per-run vehicle damage: dents/scrapes, damaged bumper/bodywork, lights and other visible signs of impact. Couple significant damage to proportionate handling/performance degradation where it strengthens the game, not random loss of control.
- Design repair/reset/retry behavior and reasonable protection against unrecoverable runs. Keep damage state separate from vehicle definitions and preserve deterministic physics.

### 3. Rival drift races
- Race physical AI opponents on existing and future routes. Rivals should drive and drift convincingly under the same underlying vehicle constraints; no teleporting or unfair hidden boosts.
- Winning is not traditional racing alone: reaching the finish is mandatory, while style quality and placement/time both matter. Explore finish qualification plus style-ranked scoring; ensure neither slow donut farming nor straight-line speed alone is a winning strategy.
- Reward clean lines, controlled drift, clipping points, transitions and finishing competitively. Show intuitive rival/sector comparisons, finish status and understandable results.
- Support distinct difficulty levels and test traffic/collision interactions separately from clean closed-course racing.

### 4. Expand the connected world and route network
- Extend the existing Svit Works valley into new, interconnected parts that supply new playable routes, not just decorative terrain or disconnected arenas.
- Possible regions (design suggestions, not fixed scope): railway/logistics district, residential outskirts, mountain switchbacks and quarry/industrial service roads. Give each a memorable visual identity and a different drift rhythm.
- Design new routes as a sequence of deliberate corners, transitions, clipping points and clear finish locations. Include shortcuts or alternate lines where they create authentic choices.
- Reuse the current terrain, road generation and material pipeline; maintain continuous driveable connections, smooth collider/mesh seams, natural landscape integration, route readability and stable native performance. Open new districts in coherent, polished slices rather than making an enormous empty map.

## Shared guardrails
- Unity 6 + Blender; preserve the signature elevated gameplay camera, Central European setting, accessible handling and expressive drift feel.
- Free drive and the current original events remain available. Existing controls, records and basic vehicle behavior should remain compatible.
- Prefer incremental, independently testable waves. Validate each feature in a real native player, use comparable telemetry and avoid conflating scripted QA with human playtesting.
- No implementation or commitment to exact balancing values is implied by this backlog. Confirm priorities against the latest playtest before starting each wave.

### Priority update: game shell and menu UX (27 December 2026)

Owner request: after current traffic/endurance work, prioritize making SIDEWAYS feel like a complete game before rival AI. Add a distinctive, polished title/main menu, mode selection (free drive, Drift School, original events, mastery, traffic), location/route selection with readable previews and medals, rendered car selection with actual handling stats, settings and a coherent start/results/retry/return flow. All options must be functional and integrate the existing systems; preserve every saved car/route record, unlock, controller and keyboard support. Use the existing garage and racing/motorsport art direction, do not introduce dummy modes or rework the physics. Rival racing and map expansion remain after this wave.

### Priority update: iconic vehicle design (27 December 2026, 14:14)

Owner feedback: “spíš bych navázal ikonickým designem/modely těch aut... působí to teď trochu low poly, boxy.” After the finished game shell (Wave 8), prioritize a cohesive art overhaul of the five existing cars before rival racing: distinct recognizable silhouettes, intentionally sculpted curved bodywork, shaped wheel arches, glass and pillars, original lights/grilles/rims and motorsport details, actual editable Blender sources and matched gameplay/garage views. Preserve handling/geometry anchors, save IDs, damage, existing modes and performance. No additional cars or new gameplay in this wave.

Owner requested ongoing verified milestones committed and pushed to https://github.com/iLoopak/Sideways (main); preserve history, no force push.

### Completed owner priority · Wave 9, Icons of the Road

Rebuilt the existing fleet with editable curved bodywork, individual wheels, lighting signatures and racing graphics. The RS now has its own shell. Applied the same export to civilian variants and ghosts, bounded cosmetic suspension travel to the cut arches, and corrected the runtime upload of deformed positions. Retained the existing motor, profiles, save identifiers, score rules, camera, menu and geography. See [the review and test evidence](Evidence/Icons/Report.md) and [the matched views](Evidence/Icons/Comparison.jpg). Rival racing and map expansion remain open.

### 5. Garage Progression & Personalization (owner, 27 December 2026, 15:25)

- Unlock model-specific spoilers/wings, side skirts, hoods, bumpers and rims, body paint and original vinyl/livery designs through route medals, drift-school mastery, clean-racing goals and other meaningful achievements. Make unlock requirements visible; avoid grind-only or pay-to-win progression.
- Build actual modeled, compatible body parts using the Wave 9 fleet's authored Blender meshes; provide live rotating garage preview, clear locked/owned/equipped states, per-car equipped loadouts and restore-to-stock. Match the look on track, including correct damage/repair, without clipping incorrect combinations.
- Separate cosmetic upgrades from any later mechanical tuning. If introducing functional upgrades, use balanced advantages/tradeoffs and distinct records or stock-class compatibility where necessary; preserve the existing handling baselines and avoid universal best builds.
- Test real unlocking, selecting, saving/relaunching, garage and gameplay appearance, damage, input parity, original records and native FPS. No new monetization or lootboxes. Schedule as a coherent later wave after the current art overhaul; do not interrupt Wave 9.

### Wave 10 · Finish With Style

First rival event delivered as Summit Duel on the existing descent. Two physical drivers compete across ten timing lines and three field levels with shared scoring, a finish cutoff and separate per-car records. [Race evidence and remaining limits](Evidence/Duel/Report.md). Other rival courses, map expansion and Garage Progression & Personalization remain future work.

### Wave 11 · Beyond Svit Works

The first connected expansion is complete. Two level crossings link the west apron to the freight sidings, tower hairpin and quay return. Freight Loop is a five-sector mastery line with per-car records. [Native drive, route film and regression checks](Evidence/Freight/Report.md). Other districts and Garage Progression & Personalization remain pending.

### Wave 12 · Tripo fleet integration

Added five playable AI-generated Tripo H2.5 derivatives alongside the five authored vehicles. Ten-car garage, per-profile handling, fitted running gear, mapped paint, damage and repair use the existing game systems. [Native evidence and performance limits](Evidence/Imports/Report.md) · [AI provenance and conversion](Tools/Imports/README.md). Garage Progression & Personalization remains pending.

### Wave 13 · Garage Progression & Personalization

The ten-car workshop adds fitted rear aero, skirts, hood vents, wheels, three body finishes and two prints per vehicle. Route medals recover old rewards, and a fresh contact-free Freight medal earns Pace Notes. Selections are cosmetic and saved per vehicle. [Native evidence and limitations](Evidence/Workshop/Report.md). Separate bumper replacements, school-specific rewards and mechanical tuning remain outside this release.

### Owner priority update · 28 December 2026, 06:59 — living world and career

Owner: “Do backlogu dej i dynamicky day and night, počasí. Kampaň závodní i s nějakým story ala nfs underground.”

Do not interrupt the current hillside district wave. These are subsequent directions, with a coherent playable slice and native verification for each.

#### 6. Dynamic time of day and weather
- Give the connected valley a continuous, adjustable day/night cycle in free drive: morning, warm afternoon, golden hour, dusk, dark night and dawn. Smooth sun/sky/ambient/fog transitions, believable city and industrial window lights, street lamps, functioning vehicle headlights and taillights. Preserve clear roads, markings and legibility from the elevated camera; no generic permanent darkness or neon.
- Add a small weather system with smooth clear, cloudy, rain and mist/fog transitions. Use coherent sky, rain particles, wet asphalt, puddle/reflection cues, tire spray and appropriate audio; prioritize measured native performance and readability. Allow deterministic weather/time selection for practice and photo comparison, avoid sudden unannounced changes during ranked events. Keep stock dry/day physics baseline and records intact; if wet grip is introduced, use bounded, predictable changes and distinct seeded weather variants/categories so medals and ghosts stay fair.
- Preserve existing route, traffic, damage/repair, workshop and vehicle functionality. Reuse the current Unity URP renderer and world layout, profile representative day, night and rain runs on M2, test transitions and persistence and production builds. Establish an atmospheric, usable first version before expanding weather types.

#### 7. Campaign / racing career — underground-inspired, original SIDEWAYS story
- Connect the existing races, mastery routes, districts, rival drivers and garage into a real campaign, not a second list of unrelated events. Inspired by the progression and atmosphere of NFS Underground, not a copy: original characters, names, fictional Central-European setting, narrative, dialogue, art, sound and identity.
- Begin as an unknown local driver with a private personal motive: his brother survived a crash after another racer pushed him off the road, and the player wants to identify that person and hand him over to police. Enter increasingly exclusive fictional underground racing circles by genuinely earning trust through competing and finishing in style. Keep it simple: a small cast, short skippable after-race dialogue (one to three brief lines), rival reactions, invitations, no paperwork/cryptic clues or police mechanics. Progress through story chapters, distinct rivals and race types, escalating stakes, new routes, cars/parts and legitimate meaningful rewards. Use the existing workshop/medal/records systems where appropriate, keep selection and previous saves compatible, and allow non-campaign free drive/practice. Story via concise in-game dialogue, messages, garage scenes and rival personalities; focused driving first, no sprawling cutscenes or excessive exposition.
- First ship a self-contained playable opening chapter with the personal motive established immediately, varied linked events that buy access to distinct crews, a real rival showdown, a concrete reward and a persistent invitation to the next, more exclusive crew. Winning creates an actual story consequence, not only a rank or trophy. Include actual win/lose/retry, visible objectives and progression, save/relaunch, unlock integrity and meaningful choices where appropriate. Then extend chapter by chapter based on native playtest; no real-world brand replicas, copied characters, dialogue, game assets or music, no monetization or grind-driven gating.

Owner clarification 28 December 07:47: brother was pushed off the road in a race; player wants to identify the driver and hand him to police. Short after-race dialogue, a few characters, no contrived paperwork. Revised design and original four-chapter campaign: [SIDEWAYS: After Hours](ROADMAP-DESIGN.md). The design contains Wave 15 (weather), Wave 16 (map/routes expansion), Wave 17 (riverfront/bridges) and Wave 18 (world transitions), Wave 19 (surface identity), Wave 20 (depth and effects), Wave 21 (opening career) briefs.

### Owner priority update · 28 December 2026, 07:49 — more world and tracks before story

Owner: “ale před story určitě rozšíření tratí/světa”.

- Finish the current hillside district wave, then Living Valley lighting/weather (Wave 15). Owner visual correction 07:53: remove projected arrows in front of the car, artificial racing-line/road symbols and debug-looking marks in normal free drive and races. Retain ordinary roadway signage/paint and underlying scoring gates. Subtle real HUD/navigation or roadside cues; optional training aids only, off by default. Verify discoverable routes and score parity.
- **Wave 16: Beyond the Valley** — another substantial connected district (quarry/service roads and longer highland approach), meaningful actual new roads, at least two substantially different playable courses including a new rival finish-and-style course, plus cross-district routes when useful; high-quality natural terrain/road integration and native verified performance. No isolated chunk or reverse-only route. The campaign needs a sufficient, varied event roster before writing it into the world.
- Owner addition 07:51: vary the real physical width of road sections; generous drift turns, ordinary roads, narrow service roads and genuinely tight passages or alleys between walls. Smooth width transitions, visible boundaries, intentional technical driving challenges; all ten cars must physically fit and complete the routes.
- **Wave 17: Two Banks** — a substantial riverfront map expansion connected to existing valley: both banks, multiple functional bridge crossings, quays/promenades, embankment roads, bridge approaches and underpasses, actual variable road widths and two distinct playable routes. Stay connected, preserve the current Riverside Rhythm; verify all ten cars, bridges, lighting/weather, actual new events and native performance before story. (Owner 07:52.)
- **Wave 18: Seamless Districts** — owner 10:28: improve transitions between environments and progressively apply visual techniques from the reel. Terrain grading/erosion-informed drainage, gradual roadside and vegetation blending, hand-authored scenery/density transition and rule-based background placement, bridges/rail/retaining transitions; unchanged driving geometry, no abrupt visual boundaries. Matched continuous drives. Brief F.
- **Wave 19: Surface Identity** — whole-world material/texture visual pass after Seamless Districts. Owner 08:57: persistent blanket patina. Inspect actual causes; reduce pervasive noisy/cloudy grunge and muddy repetition; clean grounded asphalt/brick/concrete/terrain, local realistic wear, sharp readability and distinct material response, retain intentional skids and wet weather. Matched native before/after and performance tests; no new game scope. Apply this material direction to new map assets now.
- **Wave 20: Depth & Motion** — measured incremental visual enhancements from reel: atmospheric depth and practical light shafts, facade interior proxy/mapping where useful, slip-driven smoke/dust/rain spray, coherent orientation/camera if necessary, targeted terrain/mesh LOD/clipmap-inspired culling and profiling. Avoid effects for their own sake; validate each checkpoint and preserve native performance. Brief G.
- **Wave 21: After Hours** — only after both verified new world/routes expansions and all three visual passes. Re-read the actual event roster and use the new geography where appropriate; no repeated menu filler. Keep brother's crash motive and concise after-race dialogue. First playable chapter only, not the whole campaign.
- Specific implementation briefs are in [ROADMAP-DESIGN.md](ROADMAP-DESIGN.md). No interruption to active Wave 14.

### Wave 14 · Hillside Estate

The north pass now connects to the residential outskirts. Brick Terrace adds a five-sector mastery route through the gardens and around the reading hall, with two-way free exploration. [Native runs, results and limits](Evidence/Estate/Report.md).

Freight and residential outskirts are delivered.

### Wave 15 · Living Valley and clean navigation

Free Drive now cycles through day, night, cloud, mist and rain. Six fixed practice skies, dry event handoff and return, roadside markers and HUD navigation are playable. Projected driving guides are gone. The opt-in slip coach is confined to practice and school. [Native evidence, performance and limits](Evidence/Climate/Report.md).

### Wave 16 · Beyond the Valley

The estate now joins a limestone works and highland pass through two open junctions. Kiln Road links the west terrace to the scales and quarry. Pine Divide and Ridge Duel use the east descent. Variable widths, dry competition and local board entry are live. [Drives, checks, roster and limits](Evidence/Ridge/Report.md).

### Wave 17 · Two Banks

The east quay now leads to a market, two working road bridges, a railway viaduct and two south-bank lines. Two Banks and Freight Arches are live Mastery events. [Native drives and measurements](Evidence/Banks/Report.md). Keep the intermittent Wave 16 frame slowdown open for investigation.

### Wave 18 · Seamless Districts

The graded forest drain, orchard halt and garden walls lead into Brick Terrace. The hall approaches blend into planted limestone cuttings. The quays have stepped landings, lit piers and planted rail approaches. [Matched drives and frame traces](Evidence/Joins/Report.md). Keep the ridge render hitch and isolated estate pause open.

### Wave 19 · Surface Identity

The valley uses a shared road-edge distance field, wear along wheel paths and repairs, filtered aggregate, fitted grass and masonry finishes. The contact masks retain drainage and fade at their outer edges. [Native comparisons and hitch investigation](Evidence/Finish/Report.md).

### Wave 20 · Depth & Motion

Depth now follows the crane and the sunlight. Selected windows show recessed lighting, the tire wake responds to slip and rain, and grouped skid strips reuse their meshes. The first draw of the tire effects happens during startup. [Visual comparisons, hitch diagnosis and performance](Evidence/Depth/Report.md).

Track the existing ValleyAir diagnostic on D3D11 and Metal. Revisit it with visible evidence or a proven equivalent fix. Keep the time-dependent startup delay separate from the resolved skid draw spikes.

**Owner sequence** · 21 First Shift → 22 Living Valley Traffic → 22b Open Roads → 23 Chain Reaction → 24 One Garage.

### Wave 21 · After Hours / First Shift

[Opening chapter and evidence](Evidence/Shift/Report.md). Career uses a fresh classic Factory Flow result, a choice of Radek's Freight Loop or Iva's Two Banks, then the real Club Summit Duel. The first invitation and garage pass are permanent within the local profile. Alternate conditions have no classic record or Workshop writes. Later chapters remain open.

### Wave 22 · Living Valley Traffic

Owner request, 29 December 13:21 CET. Give the existing railway an occasional moving passenger train, an original unbranded Czech regional motor railcar. Add small vessels navigating the actual river with a wake. Let both travel at natural intervals and in both directions where plausible. Verify track alignment, water height, bridge clearances, continuous arrivals and departures without pop-in, original ambient sound, pooling and LOD. Keep roads and scored routes clear, with no collision or scoring effects. Validate both in motion as a separate wave after First Shift.

Delivered in [Living Valley Traffic](Evidence/Passage/Report.md). In Free Drive and practice, a double-ended passenger motor car runs on the stone viaduct. A tug and a smaller launch share the water between the low road bridges and pass below the rail line. All three use separate sound and motion from road traffic. The next work is Open Roads, including the complete control legend review below.

### Wave 22b · Open Roads — map-first event discovery

Owner correction, 29 December 18:42 CET: the current Choose a Drive screen is an overwhelming flat list of more than twenty entries. Make the connected world and an actual interactive map the primary way to find and enter events, in the spirit of free-roaming open-world games. After Wave 22 and before Chain Reaction (23), implement this focused UX wave without disrupting First Shift. Drive to event locations, see type/locked status/medals and optional route preview on the map, then start with a small contextual interaction. Keep quick launch as a secondary convenience and ordinary garage/settings/training accessible; continue to use existing event IDs, rules, progression and save data. See [Wave 22b design brief](ROADMAP-DESIGN.md#codex-brief-i--open-roads-wave-22b).

Owner correction 19:04 CET: redesign illegible GUI control legends throughout the shell as part of Open Roads; prominent readable action buttons, high-contrast keycap/controller prompts reflecting actual bindings, clear focus and consistent back/retry. Verify small-window and gamepad usability in production, not just the map.

[Open Roads implementation and checks](Evidence/OpenRoads/Report.md). Free Drive leads from the title into the connected valley. The road survey locates the 18 existing events, with a separate link to the current career briefing. Players can pin a start, stop and confirm, or use Quick play. The controls editor and shared action prompts cover keyboard and gamepad. Keep later events on the same entry registry.

### Wave 23 · CHAIN REACTION

**Wave 23b · Gallery crossing · delivered** · [Native comparison and results](Evidence/Span/Report.md) · [Review of the original film](Evidence/Span/Review.md). Replace the repeated red panels with a visible road transformation at the fork. Show the choice before steering commitment, distinct anticipation, impact and settling, and a controllable shared slow beat. Verify the same approach fired and unfired, late decisions, reset in motion, native sound, frame pacing and release. Keep Bell Bend tactical and One Garage separate.

**Delivered · Radio ridge R3** · [Native race, before/after, route and timing evidence](Evidence/Chain/Report.md). Two bars open the gallery road at the eighth gate. One bar drops stage rock at Bell Bend. Both scenes use a shared steerable slow clock, original sound and a real escape line. First across wins in this unranked field. Wave 24 remains separate.

**Owner correction after the native pilot · 08:08–08:10** · “chtěl jsem fakt jako změnu trasy, chápu že je to asi náročné, ale nemusí jich tam být moc”, “stačí fakt pár pěknch proražení, rozbití mostu, pád sutě nebo něco”, “včetně 'bullet time slow downu', zvuky atp”.

Replace the disc pilot and large lower prompt. Acceptance requires one or two authored cinematic transformations. Open a physically separate driveable route that diverges and rejoins, with visible terrain, real boundaries, ordered gates on both branches, responsive AI choices and a fair finish. A second, smaller reaction earns its place only if it changes a real decision. Use original fictional scenery with convincing scale, shadows, layered breakaway motion and settling dust. Pair a brief steerable bullet-time beat on a real trigger with shared simulation timing, restrained camera motion, directional anticipation, impact and aftermath sound. Keep the road visible and show the safe branch. Verify both routes in the actual player, compare the pilot camera, include footage, win and loss, charge timing, reset, isolation and matched pacing.

One original closed-course arcade race with two or more physical rivals and two difficulty levels. Drift to charge two tiers. Time a local fictional obstacle or spend the larger charge to open a different line. Give everyone a warning, an escape line, exposure to the same risk and a cooldown. Race position decides the finish. Show real wins, losses, retries, AI decisions and recovery in native play. Isolate civilian traffic, campaign, classic scores, ghosts, Workshop and existing saves.

[Emric source brief](REFERENCE-EMRIC-2026-12-29.md) · Stage local Jolt-inspired prop motion in Unity, with pooled decorative fragments. Build Effekseer-inspired anticipation, impact and aftermath with the Wave 20 pool and original audio first. Only evaluate the official integration for a measured benefit. Use authored corridor states, terrain and material masks where profiling warrants them, and event-specific rival routing on the road graph. Keep the engine, terrain system and car navigation. No automatic installs, paid services or borrowed game assets.

### Wave 24 · One Garage — authored fleet identity

Owner correction, 29 December 18:41 CET: the externally generated Tripo cars do not fit the game's visual style. After Wave 21 First Shift, Wave 22 Living Valley Traffic, Wave 22b Open Roads and Wave 23 Chain Reaction, remodel all five imported cars (Nami S, Runa 16, Flint 8, Dvor 32, Vesper R) into the same original SIDEWAYS art direction as the five authored vehicles. Use the existing authored fleet as the visual benchmark: deliberate silhouettes, coherent edge treatment, sculpted body panels, restrained materials and clear details from the elevated gameplay camera. Actual geometry work, not only new paint or a filter. Preserve their distinct characters, stable IDs, handling, unlocked parts, damage, garage and saves. No new paid generation. See the [Wave 24 design brief](ROADMAP-DESIGN.md#codex-brief-h--one-garage-wave-24).
