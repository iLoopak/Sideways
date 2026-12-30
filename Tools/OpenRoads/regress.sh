#!/bin/bash
set -eu
bash Tools/OpenRoads/play.sh s22bVerifyLegacy Legacy
bash Tools/OpenRoads/play.sh s22bVerifyStreet Street
bash Tools/OpenRoads/play.sh s22bVerifySummit Race timed
bash Tools/OpenRoads/play.sh s22bVerifyProof Proof
bash Tools/OpenRoads/play.sh s22bVerifyStock Proof resume s22bVerifyProof
bash Tools/OpenRoads/play.sh s22bVerifyWorkshop Fleet tour
bash Tools/OpenRoads/play.sh s22bVerifySky Fleet climate
bash Tools/OpenRoads/play.sh s22bVerifyEstate Fleet "hill equipped"
bash Tools/OpenRoads/play.sh s22bVerifyKiln Fleet "hill ridge equipped"
bash Tools/OpenRoads/play.sh s22bVerifyRival Race "ridge timed"
bash Tools/OpenRoads/play.sh s22bVerifyFreight Fleet equipped
bash Tools/OpenRoads/play.sh s22bVerifyLoop Fleet "hill banks equipped"
bash Tools/OpenRoads/play.sh s22bVerifyReopen Fleet "hill banks resume" s22bVerifyLoop
bash Tools/OpenRoads/play.sh s22bVerifyArches Fleet "hill banks outer equipped"
