#!/bin/bash
set -eu
bash Tools/Joins/play.sh joinLegacy Legacy
bash Tools/Joins/play.sh joinStreet Street
bash Tools/Joins/play.sh joinSummit Race timed
bash Tools/Joins/play.sh joinProof Proof
bash Tools/Joins/play.sh joinStock Proof resume joinProof
bash Tools/Joins/play.sh joinWorkshop Fleet tour
bash Tools/Joins/play.sh joinSky Fleet climate
bash Tools/Joins/play.sh joinEstate Fleet "hill equipped"
bash Tools/Joins/play.sh joinKiln Fleet "hill ridge equipped"
bash Tools/Joins/play.sh joinRival Race "ridge timed"
bash Tools/Joins/play.sh joinFreight Fleet equipped
bash Tools/Joins/play.sh joinLoop Fleet "hill banks equipped"
bash Tools/Joins/play.sh joinReopen Fleet "hill banks resume" joinLoop
bash Tools/Joins/play.sh joinArches Fleet "hill banks outer equipped"
