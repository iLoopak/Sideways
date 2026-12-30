#!/bin/bash
set -eu
# Use a private copy of the previous QA application for the matched control.
test -d Builds/QA/PassageControl.app || ditto Builds/PassageQA/Session.app Builds/QA/PassageControl.app
sed 's@Builds/OpenRoadsQA/Session.app@Builds/QA/PassageControl.app@' Tools/OpenRoads/play.sh > Builds/QA/runControl.sh
bash Builds/QA/runControl.sh atlasControl Fleet 'hill banks loop timed nocapture equipped' atlasControl 1280 800 runa 5
bash Tools/OpenRoads/play.sh atlasPost Fleet 'hill banks loop timed nocapture equipped' atlasPost 1280 800 runa 5
bash Tools/OpenRoads/play.sh atlasPin Fleet 'hill banks loop timed nocapture equipped guided' atlasPin 1280 800 runa 5
bash Tools/OpenRoads/play.sh atlasMeter Fleet 'atlas timings nocapture'
python3 Tools/OpenRoads/time.py > Evidence/OpenRoads/Pacing.txt
