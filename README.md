# Sideways · Svit Works

A single-player, offline driving slice for Unity 6000.3.29f1, URP 17.3 and the Unity Input System. Launch `Builds/Mac/Sideways.app` or `Builds/Windows/Sideways.exe` with its adjacent files. In the Editor, open `Assets/Valley.unity` and press Play. The scene is built at runtime from the authored layout and Blender meshes.

[Environment pass](Evidence/Scene/Report.md) · [Matched gameplay views](Evidence/Scene/Compare.html) · [Watch the uninterrupted route](Evidence/Scene/Route.mp4)

[Compare camera views](Evidence/Compare.html) · [Watch the updated valley](Evidence/Valley.mp4) · [Handling tests and measurements](Evidence/Valley.md)

[Explore the continuous player tests](Evidence/Continuous/Drive.html) · [Continuity checks](Evidence/Continuous/Checks.txt) · [Repeat the tests](Tools/Continuous/README.md)

## First drive

Take the red Vela 240 out of the loading bay. Accelerate for about a second and a half, then steer into a bend. Once the rear steps out, ease the steering back, pulse the throttle and briefly countersteer to bring the car back in line. A short handbrake tap can start a slide. Hold the brake through a stop to reverse.

| Action | Keyboard | Gamepad |
|---|---|---|
| Drive, brake and steer | WASD or arrows | RT, LT and left stick |
| Handbrake | Space | South / A |
| Toggle continuous practice in free drive | G | Left shoulder / LB |
| Retry | R | North / Y |
| Return to practice | F | East / B |
| Routes, car and settings | Esc | Menu / Start |
| Adjust and confirm | Arrows and Enter | D-pad and A |

For uninterrupted practice press G or LB. The mint rings disappear and the practice panel tracks time, distance and transitions. Follow the river west, then climb past the transformer yard and rock cutting. Sweep wide into the timber landing to turn downhill in a single slide. Toggle again to restore the rings.

Enter a mint ring, select a route in Pit Lane or use the number row during driving. The first bronze opens the descent and Vela RS tune. The RS uses the same chassis with more engine torque and looser rear grip.

| Key | Line | Bronze | Silver | Gold |
|---|---|---:|---:|---:|
| 1 | Orbit · circle the east post within 13 m | 250 | 650 | 1200 |
| 2 | Switchback · link opposite slides by the west markers | 240 | 550 | 1000 |
| 3 | Clipping point · skim the central loading bays within 5 m | 220 | 500 | 950 |
| 4 | Summit run · cross the checkered line before time expires | 180 | 420 | 820 |

Slides pay after a short sustained entry. Speed, angle, proximity and transitions raise the rate. Repeated cells and unchanged input lose value. In free drive, previously scored ground recovers after 20–50 moving seconds away. Timed runs retain their repeat penalties throughout. A significant impact breaks the chain and costs 18%. On the descent, clean time remaining adds a finish bonus. Personal bests and settings stay local in PlayerPrefs.

## Development

Use the Unity executable with `-batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod Ship.Mac` or `-buildTarget Win64 -executeMethod Ship.Windows`. The two builds require their corresponding desktop support modules. The scene and renderer settings are included. No Blender installation is needed to play.

- Motor integrates front and rear lateral forces and yaw at 180 Hz. Valley resolves a three-disc car footprint against yard obstacles and the road corridor. Elevation follows a height profile. Pitch and roll are visual suspension responses.
- Valley and District generate the road network, workshops, foliage and railway. MeshBatch imports the original Vela, Alloy and Kiln triangles and the yard forklift from Resources. Run Blender 4.5 in the project root with `-b --factory-startup -P Tools/models.py` to regenerate the vehicle, wheel and kiln. Use the same command with `Tools/yard.py` for the forklift. Both generators use `Tools/mesh.py`.
- Drive connects Input System, camera, sound synthesis, effects, HUD and Trials. The steering assist slider adjusts countersteer and yaw correction. Eco reduces rendering resolution and disables MSAA.
- The layout is fictional. Its modular brick and concrete mill bays draw on [the Baťa complex in Zlín](https://www.batuvregion.cz/en/tips/factory-complex-take-a-tour-of-bata-s-factories-in-zlin). [Czech roadway guidance](https://mestemnakole.cz/2023/08/advocacy-manual-4-designing-roads-in-the-czech-republic/) informed lane proportions. Paved shoulders and the practice courts allow wider drift lines.
