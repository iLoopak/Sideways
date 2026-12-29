#!/bin/bash
set -eu
bash Tools/Depth/play.sh dCheckLegacy Legacy
bash Tools/Depth/play.sh dCheckStreet Street
bash Tools/Depth/play.sh dCheckSummit Race timed
bash Tools/Depth/play.sh dCheckProof Proof
bash Tools/Depth/play.sh dCheckStock Proof resume dCheckProof
bash Tools/Depth/play.sh dCheckWorkshop Fleet tour
bash Tools/Depth/play.sh dCheckSky Fleet climate
bash Tools/Depth/play.sh dCheckEstate Fleet "hill equipped"
bash Tools/Depth/play.sh dCheckKiln Fleet "hill ridge equipped"
bash Tools/Depth/play.sh dCheckRival Race "ridge timed"
bash Tools/Depth/play.sh dCheckFreight Fleet equipped
bash Tools/Depth/play.sh dCheckLoop Fleet "hill banks equipped"
bash Tools/Depth/play.sh dCheckReopen Fleet "hill banks resume" dCheckLoop
bash Tools/Depth/play.sh dCheckArches Fleet "hill banks outer equipped"
