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
