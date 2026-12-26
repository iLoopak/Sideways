# Sideways playtest notes

## Scope

Local Unity 6000.3.29f1 standalone players on Apple M2, Metal. Test players used the runtime game with a temporary input and observation harness. Release players omit it. No human endurance session, physical controller or Windows runtime was available for verification. The game has no network progression, and these tests did not upload telemetry.

## Replays

[Gameplay footage](Sideways.mp4) contains 1,079 real player frames captured at 1280 × 800, sequenced at 30 fps. It cuts between free practice, Orbit, a riverside sprint and the descent. The last two seconds hold the result screen. The recording is silent. The capture timestep was fixed and is excluded from pacing estimates. The downhill controller aimed ahead on the road and varied the pedals. The other clips used timed inputs. The recording predates the final west siding, explicit audio source and packaging changes.

- Initial full-lock throttle test reached roughly 8° of slip. Less rear grip under torque and revised yaw resistance produced 36–45° under the same command. A half-second handbrake entry reached about 46°. A later reversal produced a counted link. Hard contact broke the chain and reduced the score. Reverse at low speed did not earn points.
- Switchback logged two separate linked passes through the west court. Clipping Point increased from 0 to 38 close to the loading bay and stopped scoring outside the zone. These were partial runs. Their medal balance still needs human testing.
- Orbit initially gave too much credit for constant input. In the revised run, modulation and a handbrake correction earned 779, silver. Holding the same circle afterwards left the score at 779 until time expired. The earlier saved bronze-or-better result enabled the descent on a subsequent launch.
- A factory corner originally encroached on the downhill finish. After narrowing and shifting that building, the test crossed without contact in about 17.3 seconds for 198 points, bronze.
- Virtual Input System devices exercised analog steering and throttle, handbrake, keyboard routes, pause, D-pad selection, return to practice and reset. The AudioListener output buffer contained signal up to about 0.81 peak during the test. This checks signal generation, not mix quality.
- The riverside acceleration run reached approximately 88 km/h. At 1440 × 900 the 17-second test averaged 59.4 fps with frame times of 16.67 ms median, 17.45 ms p95 and 32.53 ms p99, excluding the first 30 recorded frames.
- The revised 30-second Orbit replay at 1280 × 800 averaged 57.3 fps with 17.65 ms p95 and 50.52 ms p99. A 45-second free circle with background compilation averaged 42.1 fps. Both logged every frame to disk, took periodic screenshots and slowed sharply after about 26 seconds.

## Reproduction

The optional harnesses live outside Assets as text. Use a disposable working copy. Copy Tools/Replay.txt to Assets/Drive/Replay.cs and build with Ship.Mac. Place one Tools/Drives file in a fresh directory as `input`, and set SIDEWAYS_TEST to that absolute directory when launching the QA executable. A file named `capture` in that directory enables per-frame screenshots. Run the initial medal test before a locked descent. Run `python3 Tools/profile.py proof` for the existing Builds/QA/proof trace. Use Tools/Inputs.txt instead of Replay.txt for virtual device playback. Tools/Pacing.txt and Tools/Measure.txt contain the isolated performance harness and its editor build command.

Each replay row holds the segment end time, steering, throttle, brake, handbrake and optional reset coordinates, heading and event index. The final optional follow token engages downhill steering. Traces are local diagnostic files. Best scores in early QA runs used the template preference domain. Release builds use com.svitworks.sideways.

## Frame pacing investigation

With the player focused, fixed steering and throttle, 60 warmup frames, no capture, no background compilation and memory-only sampling, the original 1280 × 800 test averaged 59.96 fps for the first 25 seconds, then 25.04 fps through 42 seconds. An 800 × 500 run repeated the decline. The profiler sample showed the main thread mostly in the application event wait. These observations motivated testing timer precision separately from GPU cost. See [baseline intervals](baseline.csv), [Orbit](orbit.csv), [zone inputs and scores](zones.csv) and [input and audio samples](controls.txt). Repeated steering continued to hold about 36° at 10.4 m/s while the score was capped.

The macOS player now uses NSProcessInfo to request interactive timer precision while driving in the foreground. It releases that activity on pause, results, focus loss or shutdown, and allows system idle sleep. With the same 1280 × 800 input sequence the [adjusted run](pacing.csv) held 59.98 fps across 2,519 frames over 42 seconds. Median, p95 and p99 were 16.67, 17.68 and 17.76 ms. The final 17 seconds averaged 60.00 fps. Run `python3 Tools/pacing.py Evidence/pacing.csv` to reproduce these statistics. This measures Unity frame intervals on the test Mac, not screen presentation latency or Windows performance.
