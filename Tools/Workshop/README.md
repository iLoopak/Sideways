# Workshop reproduction

Run from the repository root. Blender 4.5 in background mode with `-P Tools/Workshop/wheels.py` exports Works rims using the Icons generator. Intermediate Blender files stay in Builds/QA/RimSources. Run `python3 Tools/Workshop/fair.py` to reproduce the three smoothed derivatives from Git revision 60daa7b. This requires the original Git history. The source models are AI-generated Tripo H2.5 outputs. [Source identifiers, terms and conversion](../Imports/README.md). No service call is involved.

In a disposable clean worktree run `python3 Tools/Workshop/qa.py` once. It extends the Imports harness and temporarily installs test sources and a HUD suppression hook. Build with the Unity editor in batch mode using OSXUniversal and executeMethod Measure.Pacing. Never ship this worktree. The older install.sh and Measure.txt are for the isolated wing pilot.

On macOS, with a unique output and preferences name per new run, use these commands.

```sh
bash Tools/Workshop/run.sh workTour Fleet tour
bash Tools/Workshop/run.sh workSmall Fleet tour workSmall 960 600
bash Tools/Workshop/run.sh workWide Fleet tour workWide 1280 720
bash Tools/Workshop/run.sh workProof Proof
bash Tools/Workshop/run.sh workSaved Proof resume workProof
bash Tools/Workshop/run.sh workArt Art film
bash Tools/Workshop/run.sh workLegacy Legacy
bash Tools/Workshop/run.sh workTraffic Street
bash Tools/Workshop/run.sh workDuel Race timed
bash Tools/Workshop/run.sh afterShopA Fleet timed
bash Tools/Workshop/run.sh workFitA Fleet 'timed equipped'
bash Tools/Workshop/gallery.sh
```

The runner signs only the disposable ShopQA app and writes under Builds/QA and Logs. Proof uses the real Freight result. Art and equipped deliberately seed medal records and cosmetics in their isolated player preferences for coverage. Compare timings with Tools/Imports/results.py. Keep frame capture, encoding and builds away from timing runs.
