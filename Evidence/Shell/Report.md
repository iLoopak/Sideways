# SIDEWAYS / Wave 8

[Contact sheet](Contact.jpg) · [Uncut 49.1-second interaction](Flow.mp4) · [Native checks](Checks.txt) · [Raw traces](Telemetry.zip) · [Test instructions](../../Tools/Shell/README.md)

## Art and navigation

The [title](Screens/Title.jpg) uses original slanted lettering with a four-unit offset across the waist. The cut also appears on focused rows, number plates, buttons and the HUD. A live camera looks across the car toward the mill and riverside trees. Twenty candidate compositions were compared. The second pass tightened the A and Y, moved the HUD stripe clear of the type and raised the route preview to clear the summary at 16:9.

The [route board](Screens/Forest.jpg) projects the actual mastery polyline and sector exits. Choose an entry, review the [grid](Screens/Grid.jpg) and start or change car. [Garage](Screens/Garage.jpg) and [lineup](Screens/Lineup.jpg) use the five original vehicle assets and profiles. [Records](Screens/Records.jpg), [driver settings](Screens/Settings.jpg), [controls](Screens/Guide.jpg), [pause](Screens/Pause.jpg), [finish](Screens/Results.jpg) and [traffic](Screens/Traffic.jpg) share the same type and focus treatment. The route preference uses a separate key. Existing score, split, ghost, unlock and vehicle keys remain authoritative.

Fonts are Barlow SemiBold, Barlow Condensed ExtraBold and IBM Plex Mono Medium, bundled under SIL OFL 1.1. See the [Barlow](../../Assets/Resources/Type/barlow-OFL.txt), [Barlow Condensed](../../Assets/Resources/Type/barlowcondensed-OFL.txt) and [Plex](../../Assets/Resources/Type/ibmplexmono-OFL.txt) licenses. [Lettering source](../../Tools/Shell/lettering.mjs)

## Native verification

All 28 shell assertions passed separately at 1280 × 800, [1280 × 720](Scale/shellWide-Forest.jpg) and [960 × 600](Scale/shellSmall-Forest.jpg). A fresh isolated profile checked the locked RS and Full Run, explicit vehicle selection, timed result, retry, pause, abandon confirmation, settings, traffic toggle, ghost setting, normal route entry and back navigation. Relaunch restored Pico 13, Riverside Rhythm, 70% assist, 55% audio, Eco and ghost off. A second relaunch with invalid IDs fell back to Vela 240 and Free Drive.

The film is silent. It contains 1,473 consecutive 30 fps samples of the native Mac test player from title to return home, including a complete Orbit attempt, retry and confirmation. Menu inputs were virtual keyboard, mouse and gamepad events. A scripted driver supplied the car controls. A post-recording check in that session expected Back to reset focus to Play. The UI correctly kept Settings focused. The test was corrected and the complete suite rerun. The independent screenshots and film differ in dwell time and Orbit score.

## Driving regression

On Apple M2 at 1280 × 800, [5,401 driving and camera samples](Matched.txt) matched 84601a4. Both builds averaged 59.9 fps. The 95th percentile changed from 17.49 to 18.71 ms. The two Vela [handling reports](Handling.txt) matched byte for byte.

Both [traffic runs](Traffic.txt) reproduced all 3,093 gameplay samples. The 80 traffic checks included repair, old saves, compatible ghosts and clean transitions to school and mastery. Clean, scrape and heavy runs scored 1,130, 871 and 318. The first clean measurement overlapped contact sheet processing and averaged 56.3 fps. A solo rerun measured 58.9, 59.9 and 60.0 fps respectively. The scrape frame took 24.85 ms and the heavy hit 17.41 ms.

The universal Mac release passed code signature verification and launched on Metal without logged exceptions. A separate live window inspection timed out. Gameplay captures and interaction checks used the instrumented native build. The shipping Mac and Windows x64 assemblies exclude the driver. Both ZIPs passed integrity tests. No physical gamepad or Windows runtime was tested.
