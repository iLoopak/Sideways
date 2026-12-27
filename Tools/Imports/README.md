# Tripo fleet · AI-generated source disclosure

These five vehicles use **AI-generated Tripo Studio H2.5 Free Outputs**, generated December 27, 2026. [Manifest](manifest.json) preserves each prompt, Tripo public URL and asset ID, byte count and SHA-256. The raw files are retained locally under Builds/QA/TripoPilot and excluded from Git. The original Vela 240, Vela RS, Pico 13, Regent 30 and Strix GT remain the Wave 9 authored fleet.

| In-game car | ID | Source file stem |
| --- | --- | --- |
| Nami S | nami | Sideways-Hero-Coupe-Tripo-H25 |
| Runa 16 | runa | Sideways-Rally-Hatch-Tripo-H25 |
| Flint 8 | flint | Sideways-Muscle-Coupe-Tripo-H25 |
| Dvor 32 | dvor | Sideways-Executive-Sedan-Tripo-H25 |
| Vesper R | vesper | Sideways-Midengine-Tripo-H25 |

[Tripo terms §5.2.1](https://www.tripo3d.ai/terms) permit modification, redistribution and commercial use of free outputs to the extent the rights can be granted. Free outputs are public. Third-party rights and AI labeling obligations remain. No exclusivity, affiliation or clearance guarantee is claimed. The runtime binary format cannot carry the GLB scene metadata directly. This disclosure, the manifest and the in-game source label accompany the conversions. The sources were hash-checked and left untouched. No new generation or purchase is involved.

## Reproduction

Run from the repository root. Supply the hash-matched GLBs in the directory above. Create Builds/QA/ImportStudy. Use Blender 4.5 in background mode with factory settings and --python-exit-code 1.

1. Run study.py in Blender for five views per source, then measure.py in Blender to check tyre and body geometry.
2. Run convert.py in Blender. An optional trailing -- Vesper restricts regeneration to that vehicle. The script reuses the project’s wheel construction helpers. It removes the stray panel on Flint, recesses the front emblem area on Dvor and fits an unbranded grille. It cuts out the fused wheels and reworks proportions and openings, then adds independent wheels, wells, glazing, seals, lamps and exhaust outlets. Body .bytes uses SV12 with corner UVs and packed normals. Wheels remain SWV9. The original material maps supply the paint.
3. Run python3 Tools/Imports/textures.py with ffmpeg available. Each 2048 px sRGB color atlas is paired with a 1024 px linear RGBA map containing normal X/Y, roughness and metallic. Unity imports mipmaps. One material combines these maps with the existing valley lighting and the damage pass. Run python3 Tools/Imports/audit.py to check counts, extents and tyre clearance at sampled vertices. The margin includes a conservative 32 mm suspension allowance.
4. After a Mac build, run bash Tools/Imports/benchmark.sh for the original handling comparison, fleet maneuvers and Freight Loop bench. The 30-minute fleet test advances simulated time offline.

## Native QA

In a disposable checkout, use bash Tools/Imports/install.sh for inspection and damage footage, or bash Tools/Imports/route.sh on clean sources for the full-route harness. Run Unity with -batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Measure.Pacing. Use an isolated, fresh bundle identifier, ad-hoc sign and run the Session executable at 1280 × 800 windowed with SIDEWAYS_TEST set to the absolute output folder. Tests seed PlayerPrefs. Remove injected Replay.cs, Measure.cs, generated meta files and the inspection-only Hud.cs line before normal builds.

The inspection harness accepts a film marker file and writes to the selected folder. Use bash Tools/Imports/gallery.sh with its folder name under Builds/QA. For the route harness write the lower-case vehicle ID into a car file and add a timed marker. Reuse the bundle ID in a new folder containing car and resume to verify persistence. The driver supplies steering, pedals and handbrake. All gameplay motion uses the shipping motor.

For the combined verification build used here, run python3 Tools/Imports/qa.py from clean sources in place of either installer. This joins the existing fixture hooks with a dispatcher and prefixes conflicting private names. Use the same Measure.Pacing command. In the output directory add a file named fixture containing one of Fleet (full route), Art (photography), Race (Summit Duel), Street (traffic) or Legacy (90-second replay). Use the same mode marker files as each individual harness. Remove Pilot.cs and RoadChecks.cs and their metadata too before production. Run python3 Tools/Imports/results.py with one or more timed output folders. For a film run, bash Tools/Imports/gallery.sh takes the output directory name relative to Builds/QA.
